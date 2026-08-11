using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using BL_Common;
using RestSharp;

namespace DentaSoft.LinkForms
{
    public partial class pg_pp_MCustomerTransfer : System.Web.UI.Page
    {
        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const byte pconstDataSet_Table_HR_mEmployeeDepartmentmapping = 0;
        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    var dbName = Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]).ToString().ToUpper();
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCustomer_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfCustomerid.Value = Request.QueryString["ModuleID"];
                        txtCustomerCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtCustomer.Text = Server.UrlDecode(Request.QueryString["Description"]);
                        txtCustomerCode.Enabled = false;
                        txtCustomer.Enabled = false;
                        Set_Grid_Value_From_DataSet(false, false);

                        DataSet Dataset_MySQL_DataSet = new DataSet();
                        Dataset_MySQL_DataSet = objWS_ProductionPlanning.Get_UserPassword(txtCustomerCode.Text);
                        if (Dataset_MySQL_DataSet.Tables[0].Rows.Count > 0)
                        {
                            ViewState["Password"] = Convert.ToString(Dataset_MySQL_DataSet.Tables[0].Rows[0]["UserPassword"]);
                            //Convert.ToInt32(Dataset_MySQL_DataSet.Tables[0].Rows[0]["CompanyID"]);
                        }
                        else
                        {
                            ViewState["Password"] = "";
                        }
                    }
                    else
                    {

                    }
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDatabase, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.DatabaseConfiguration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, dbName, "CustomerTransfer");
                    cmbCustomerUserRolePortal.Enabled = false;
                    cmbCustomerUserRoleMobileApp.Enabled = false;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        protected void cmbDatabase_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {
                var DatabaseName = cmbDatabase.SelectedItem.Text.ToUpper();
                if (DatabaseName == "")
                {
                    Clear_Page_Control();
                }
                else
                {
                    var connectionSting = "DentaSoftConnectionStringTransfer" + cmbDatabase.SelectedItem.Text;
                    BL_Common.Login_Information.varConnectionStringTransfer = ConfigurationManager.ConnectionStrings["" + connectionSting + ""].ToString();
                    DataSet Dataset_MySQL_DataSet = new DataSet();
                    Dataset_MySQL_DataSet = objWS_ProductionPlanning.DatabaseApiUrl(Convert.ToInt32(cmbDatabase.SelectedValue));
                    ViewState["API_URL"] = Convert.ToString(Dataset_MySQL_DataSet.Tables[0].Rows[0]["API_URL"]);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrganizationUnitCode, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 7, 0, 0);
                    
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void cmbOrganizationUnitCode_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (cmbOrganizationUnitCode.SelectedValue != "")
                {
                    DataSet Dataset_MySQL_DataSet = new DataSet();
                    Dataset_MySQL_DataSet = objWS_HR.GetChartOfAccountIdAndCompanyId(Convert.ToInt32(cmbOrganizationUnitCode.SelectedValue));
                    if (Dataset_MySQL_DataSet != null)
                    {

                        ViewState["ChartOfAccountID"] = Convert.ToInt32(Dataset_MySQL_DataSet.Tables[0].Rows[0]["ChartOfAccountID"]);
                        ViewState["CompanyID"] = Convert.ToInt32(Dataset_MySQL_DataSet.Tables[0].Rows[0]["CompanyID"]);
                        ViewState["CurrencyID"] = Convert.ToInt32(Dataset_MySQL_DataSet.Tables[0].Rows[0]["CurrencyID"]);
                        Fill_Combo();
                        Check_Customer_Exists(Convert.ToInt32(cmbOrganizationUnitCode.SelectedValue));

                    }
                }
                else
                {
                    ajxmngr.Alert("Please select Organization Unit");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrganizationUnitCode);
                    return;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerArea, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, cmbOrganizationUnitCode.SelectedValue, Convert.ToInt32(ViewState["CompanyID"]));
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccountGroup, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2, cmbOrganizationUnitCode.SelectedValue, Convert.ToInt32(ViewState["CompanyID"]));
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPriceList, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 3, cmbOrganizationUnitCode.SelectedValue, Convert.ToInt32(ViewState["CompanyID"]));
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerUserRolePortal, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 4, cmbOrganizationUnitCode.SelectedValue, Convert.ToInt32(ViewState["CompanyID"]));
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerUserRoleMobileApp, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 5, cmbOrganizationUnitCode.SelectedValue, Convert.ToInt32(ViewState["CompanyID"]));
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSaleTypeGroup, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 6, cmbOrganizationUnitCode.SelectedValue, Convert.ToInt32(ViewState["CompanyID"]));
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCostCenter, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 7, cmbOrganizationUnitCode.SelectedValue, Convert.ToInt32(ViewState["CompanyID"]));
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSalesPriceList, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 8, cmbOrganizationUnitCode.SelectedValue, Convert.ToInt32(ViewState["CompanyID"]));
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSalesZone, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 9, cmbOrganizationUnitCode.SelectedValue, Convert.ToInt32(ViewState["CompanyID"]));
        }
        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, bool varFromClearScreen)
        {

            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //SearchResult = objWS_ProductionPlanning.PP_MCustomer_Search(
            //            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
            //            objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerid.Value), 0, txtCustomerCode.Text, txtCustomer.Text, 0, 0, 0, 0, 0, 0,
            //                                               objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, "", "", "", 0, false, 0, 0, 0, 0,
            //                                               out Sql_MyDataSet, out SQL_MyDataAdapter);

            SearchResult = objWS_ProductionPlanning.PP_MCustomer_Search(
                       Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                       objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerid.Value), 0, txtCustomerCode.Text, txtCustomer.Text, 0, 0, 0, 0, 0, 0,
                                                          objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, "", "", "", 0, false, 0, 0, 0, 0,
                                                          out Sql_MyDataSet, out SQL_MyDataAdapter);

            ViewState["Customer_Transfer_DataSet"] = Sql_MyDataSet;
            Session["Customer_Transfer_DataAdapter"] = SQL_MyDataAdapter;
        }
        
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SavingValidation()
        {
            string Message = string.Empty;
            Message = cmbDatabase.SelectedItem.Text;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            Check_Customer_Exists(Convert.ToInt32(cmbOrganizationUnitCode.SelectedValue));
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    string varCustomerCode;
                    int varError_Number = 0;
                    int varCustomerID;
                    string varerrMsg = "";
                    DateTime strCustomerWinDate;

                    if (chkCreateCustomerUser.Checked)
                    {
                        int PortalId = Convert.ToInt32(cmbCustomerUserRolePortal.SelectedValue);
                        if (PortalId == 0)
                        {
                            ajxmngr.Alert("Please Select User Role for Customer Portal");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerUserRolePortal);
                            return;
                        }

                        int MobileAppId = Convert.ToInt32(cmbCustomerUserRoleMobileApp.SelectedValue);
                        if (MobileAppId == 0)
                        {
                            ajxmngr.Alert("Please Select User Role for MobileApp Portal");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerUserRoleMobileApp);
                            return;
                        }

                        var MobileNo = Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["MobileNO"].ToString());
                        var EmailId = Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["EmailID"].ToString());
                        if ((MobileNo == "") || (MobileNo == null))
                        {
                            ajxmngr.Alert("Please Enter Mobile No");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerUserRoleMobileApp);
                            return;
                        }

                        if ((EmailId == "") || (EmailId == null))
                        {
                            ajxmngr.Alert("Please Enter Email Id");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerUserRoleMobileApp);
                            return;
                        }
                    }

                    if ((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerWinDate"].ToString() == "")
                    {
                        strCustomerWinDate = objLogin_Information.NullDate;
                    }
                    else
                    {
                        strCustomerWinDate = Convert.ToDateTime((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerWinDate"].ToString() == "" ? objLogin_Information.NullDate.ToString() : (ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerWinDate"].ToString());
                    }

                    TimeSpan varTimeIn = new TimeSpan();
                    DateTime varPreferCallingTime;
                    varTimeIn = Convert.ToDateTime((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PreferedCallingTime"].ToString()).TimeOfDay;
                    varPreferCallingTime = objLogin_Information.NullDate;
                    varPreferCallingTime = varPreferCallingTime.AddMinutes(varTimeIn.TotalMinutes);
                    string DatabaseName = Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]).ToString().ToUpper();

                    if (SavingValidation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        CUSTOMEROTHERINFO customerotherinfo = new CUSTOMEROTHERINFO();
                        customerotherinfo.CustomerID = 0;
                        customerotherinfo.Code = txtCustomerCode.Text;
                        customerotherinfo.Description = txtCustomer.Text;
                        customerotherinfo.LoginCurrencyID = Convert.ToInt32(ViewState["CurrencyID"]); ;
                        customerotherinfo.LoginLoginChartOfAccountID = Convert.ToInt32(ViewState["ChartOfAccountID"]);
                        customerotherinfo.AccountGroupID = Convert.ToInt32(cmbAccountGroup.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAccountGroup.SelectedValue);
                        //Convert.ToInt32(cmbAccountGroup.SelectedValue);
                        customerotherinfo.varLogingCompanyID = Convert.ToInt32(ViewState["CompanyID"]); //Convert.ToInt32(cmbDatabase.SelectedValue);
                        customerotherinfo.ModifyByID = 1;
                        customerotherinfo.ControlAccountTypeID = Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Customer_Receivable_Account);
                        customerotherinfo.varCustomerAreaID = Convert.ToInt32(cmbCustomerArea.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerArea.SelectedValue);
                        customerotherinfo.CustomizedPriceList = Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomizedPriceList"].ToString());
                        customerotherinfo.MobileNO = Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["MobileNO"].ToString());
                        customerotherinfo.EmailID = Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["EmailID"].ToString());
                        customerotherinfo.CustomerUserRoleIDPortal = Convert.ToInt32(cmbCustomerUserRolePortal.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerUserRolePortal.SelectedValue);
                        customerotherinfo.CustomerUserRoleIDMobileApp = Convert.ToInt32(cmbCustomerUserRoleMobileApp.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerUserRoleMobileApp.SelectedValue);
                        customerotherinfo.CreateCustomerUser = chkCreateCustomerUser.Checked;
                        customerotherinfo.UserPassword = Convert.ToString(ViewState["Password"]);
                        customerotherinfo.SaleTypeGroupId = Convert.ToInt32(cmbSaleTypeGroup.SelectedValue);
                        customerotherinfo.CostCenterId = Convert.ToInt32(cmbCostCenter.SelectedValue);


                        varError_Number = objWS_ProductionPlanning.PP_MCustomer_Insert(
                                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                                    objLogin_Information.LoginLanguageID,
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerAccountDefinationID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerGroupID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ProspectID"].ToString()),
                                    txtCustomerCode.Text.Trim(), txtCustomer.Text.Trim(),
                                    Convert.ToByte((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerLanguageID"].ToString()),
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["IsPrimary"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ParentCustomerID"].ToString()),
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["IsGroupCustomer"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CompanyID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["DownloadInformationID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerCreditID"].ToString()),
                                    //Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerAreaID"].ToString()),
                                    Convert.ToInt32(cmbCustomerArea.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerArea.SelectedValue),
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["OverruleCreditCheck"].ToString()),
                                    Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["OverruleReason"].ToString()),
                                    //Convert.ToDateTime((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerWinDate"].ToString() == "" ? objLogin_Information.NullDate.ToString() : (ViewState["HR_memployee_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerWinDate"].ToString()),
                                    strCustomerWinDate,
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["TeethNumberingSystemID"].ToString()),
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["QualityWise"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["QualityFeedBackID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PreferenceFeedBackID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PayTermID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerStatementNoteID"].ToString()),
                                    Convert.ToByte((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CurrencyID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["GroupTCDID"].ToString()),
                                    Convert.ToByte((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["UploadScanDocBasedOnID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["EmergencyGroupTCDID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ProductID"].ToString()),
                                    Convert.ToInt32(cmbPriceList.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPriceList.SelectedValue),
                                    //Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ParentPriceListID"].ToString()),
                                    //Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ParentPriceListID"].ToString()),
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PrintDeliveryChallan"].ToString()),
                                    Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ShippingDetails"].ToString()),
                                    Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Remark"].ToString()),
                                    Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CompanyName"].ToString()),
                                    Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["EmailIDForQualityFeedBack"].ToString()),
                                    1,
                                    1,
                                    false,
                                   // (bool)ViewState["AutomaticNumberingSystem"],
                                    Convert.ToDecimal((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["NoOfShipments"].ToString()),
                                    Convert.ToDecimal((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["RatePerShipment"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerContactProfileID"].ToString()),
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["RateFix"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ShipmentRateSheetID"].ToString()),
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ShippingChargeApply"].ToString()),
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ConvenienceFeeApply"].ToString()),
                                    Convert.ToDecimal((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ConvenienceFee"].ToString()),
                                    Convert.ToByte((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ConvenienceFeeCriteria"].ToString()),
                                    Convert.ToByte((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["NatureOfBusinessID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["ShipmentTypeID"].ToString()),
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["BlockDelivery"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["BDID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["SourceID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["EventID"].ToString()),
                                    Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Reference"].ToString()),
                                    Convert.ToDecimal((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["Rating"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["DeliveryZoneID"].ToString()),
                                    //Convert.ToDateTime((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PreferedCallingTime"].ToString()),
                                    varPreferCallingTime,
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["BlockCSI"].ToString()),
                                    Convert.ToInt32(cmbPriceList.SelectedValue),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CategoryID"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["PaymentCategoryID"].ToString()),
                                    out varCustomerCode, out varCustomerID,
                                    customerotherinfo,
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["IsPODPrint"].ToString()),
                                    out varerrMsg,
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["GroupCustomerID"].ToString()),
                                    Convert.ToInt32(cmbOrganizationUnitCode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOrganizationUnitCode.SelectedValue),
                                    true, DatabaseName,0, Convert.ToInt32(cmbSalesPriceList.SelectedValue), Convert.ToInt32(cmbSalesZone.SelectedValue),
                                    Convert.ToBoolean((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["IsBilling_Shiiping_address"].ToString()),
                                    Convert.ToInt32((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["GSTStateID"].ToString()),
                                    Convert.ToString((ViewState["Customer_Transfer_DataSet"] as DataSet).Tables[0].Rows[0]["CustomerType"].ToString())
                                    );
                        if (varError_Number == 0 && varerrMsg == "")
                        {
                            ////CUSTOMEROTHERINFO customerotherinfo = new CUSTOMEROTHERINFO();

                            
                            if (chkCreateCustomerUser.Checked)
                            {
                                if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                                {
                                    try
                                    {
                                        CometChat_Login(txtCustomerCode.Text, 1,Convert.ToInt32(cmbDatabase.SelectedValue));

                                    }
                                    catch (Exception ex)
                                    {
                                        ajxmngr.Alert(ex.Message);
                                        throw;
                                    }
                                }
                            }
                            Clear_Page_Control();
                            ajxmngr.Alert("Customer Transfer Successfully.");
                            

                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString();
                            
                            ViewState["ConfirmationPostBack"] = true;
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
                                ajxmngr.Alert(varerrMsg);
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }
            
        }
        private void Clear_Page_Control()
        {            
            cmbOrganizationUnitCode.Items.Clear();
            cmbAccountGroup.Items.Clear();
            cmbPriceList.Items.Clear();
            cmbCustomerArea.Items.Clear();
            cmbCustomerUserRoleMobileApp.Items.Clear();
            cmbCustomerUserRolePortal.Items.Clear();
            cmbDatabase.SelectedValue = "0";
            cmbSaleTypeGroup.Items.Clear();
            cmbCostCenter.Items.Clear();
            cmbSalesPriceList.Items.Clear();
            cmbSalesZone.Items.Clear();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
        }
        protected void Check_Customer_Exists(int OrganizationUnitId)
        {
            string Message = string.Empty;
            Message = cmbDatabase.SelectedItem.Text;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            if (objWS_ProductionPlanning.Check_Customer_Exists(txtCustomerCode.Text, txtCustomer.Text,OrganizationUnitId, Convert.ToInt32(ViewState["CompanyID"])))
            {
                ajxmngr.Alert("Customer Already Exists in " + Message + " ..!");
                btnSave.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDatabase);
                return;
            }
            else
            {
                btnSave.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDatabase);
            }
        }

        protected void chkCreateCustomerUser_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCreateCustomerUser.Checked)
            {
                //lblName.CssClass = lblName.CssClass.Replace("required", "")
                lblUserRolePortal.Attributes.Add("class", "validation");
                lblCustomerUserRoleMobileApp.Attributes.Add("class", "validation");
                cmbCustomerUserRolePortal.Enabled = true;
                cmbCustomerUserRoleMobileApp.Enabled = true;


            }
            else
            {
                cmbCustomerUserRoleMobileApp.SelectedValue = "0";
                cmbCustomerUserRolePortal.SelectedValue = "0";
                //chkCreateCustomerUser.Enabled = true;
                lblUserRolePortal.Attributes.Remove("class");
                lblCustomerUserRoleMobileApp.Attributes.Remove("class");
                cmbCustomerUserRolePortal.Enabled = false;
                cmbCustomerUserRoleMobileApp.Enabled = false;
            }
        }
        public void CometChat_Login(string UserCode, int FlagID,int companyId)
        {

            var client = new RestClient(Convert.ToString(ViewState["API_URL"]) + "Mobile/Cometchat_Login");
            //var client = new RestClient(Convert.ToString("https://localhost:44354/api") + "/Mobile/Cometchat_Login");

            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AlwaysMultipartFormData = true;
            request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + UserCode + "\",\"FlagID\":\"" + FlagID + "\"}");
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);

        }

       

    }
}