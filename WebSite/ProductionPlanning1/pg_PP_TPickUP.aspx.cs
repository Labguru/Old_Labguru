using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using Ionic.Zip;
using System.Configuration;

namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_PP_TPickUP : System.Web.UI.Page
    {


        #region Varible_Declaration

        const string pconst_grdPickUp_Edit = "Edit";
        const string pconst_grdPickUp_Delete = "Delete";

        const string pconst_grdPickUp_PickNo = "PickNo";
        const string pconst_grdPickUp_PickUpID = "PickUpID";
        const string pconst_grdPickUp_Code = "Code";
        const string pconst_grdPickUp_CustomerID = "CustomerID";
        const string pconst_grdPickUp_Customer = "Customer";
        const string pconst_grdPickUp_OfficeID = "OfficeID";
        const string pconst_grdPickUp_Office = "Office";
        const string pconst_grdPickUp_CityID = "CityID";
        const string pconst_grdPickUp_City = "City";
        const string pconst_grdPickUp_StationID = "StationID";
        const string pconst_grdPickUp_Station = "Station";
        const string pconst_grdPickUp_StateID = "StateID";
        const string pconst_grdPickUp_State = "State";
        const string pconst_grdPickUp_AreaID = "AreaID";
        const string pconst_grdPickUp_Area = "Area";
        const string pconst_grdPickUp_PickUPDatetime = "PickUPDatetime";
        const string pconst_grdPickUp_PickUPDatetime1 = "PickUPDatetime1";
        const string pconst_grdPickUp_PickUPDone = "PickUPDone";
        const string pconst_grdPickUp_OUDescription = "OUDescription";
        const string pconst_grdPickUp_Ageing = "Ageing";
        const string pconst_grdPickUp_EmployeeID = "EmployeeID";
        const string pconst_grdPickUp_EmployeeCode = "EmployeeCode";
        const string pconst_grdPickUp_Employee = "Employee#";
        const string pconst_grdPickUp_Contact = "Contact";
        const string pconst_grdPickUp_PickUPDoneDatetime = "PickUPDoneDatetime";
        const string pconst_grdPickUp_Manual = "Manual";
        const string pconst_grdPickUp_CreationDate = "CreationDate";
        const string pconst_grdPickUp_ModifedBy = "ModifedBy";
        const string pconst_grdPickUp_ModificationDate = "ModificationDate";


        const byte pconstDataSet_Table_PP_TPickUp = 0;

        const int pconst_grdPickUp_ColIndex_Update = 0;
        const int pconst_grdPickUp_ColIndex_Delete = 1;
        const int pconst_grdPickUp_ColIndex_PickUpID = 2;
        const int pconst_grdPickUp_ColIndex_PickNo = 3;
        const int pconst_grdPickUp_ColIndex_Code = 4;
        const int pconst_grdPickUp_ColIndex_CustomerID = 5;
        const int pconst_grdPickUp_ColIndex_Customer = 6;
        const int pconst_grdPickUp_ColIndex_OfficeID = 7;
        const int pconst_grdPickUp_ColIndex_Office = 8;
        const int pconst_grdPickUp_ColIndex_StateID = 9;
        const int pconst_grdPickUp_ColIndex_State = 10;
        const int pconst_grdPickUp_ColIndex_CityID = 11;
        const int pconst_grdPickUp_ColIndex_City = 12;
        const int pconst_grdPickUp_ColIndex_StationID = 13;
        const int pconst_grdPickUp_ColIndex_Station = 14;
        const int pconst_grdPickUp_ColIndex_AreaID = 15;
        const int pconst_grdPickUp_ColIndex_Area = 16;
        const int pconst_grdPickUp_ColIndex_Manual = 17;
        const int pconst_grdPickUp_ColIndex_CreationDate = 18;
        const int pconst_grdPickUp_ColIndex_PickUPDatetime = 19;
        const int pconst_grdPickUp_ColIndex_PickUPDatetime1 = 20;
        const int pconst_grdPickUp_ColIndex_PickUPDone = 21;
        const int pconst_grdPickUp_ColIndex_PickUPDoneDatetime = 22;
        const int pconst_grdPickUp_ColIndex_OUDescription = 23;
        const int pconst_grdPickUp_ColIndex_Ageing = 24;
        const int pconst_grdPickUp_ColIndex_EmployeeID = 25;
        const int pconst_grdPickUp_ColIndex_EmployeeCode = 26;
        const int pconst_grdPickUp_ColIndex_Employee = 27;
        const int pconst_grdPickUp_ColIndex_Contact = 28;
        const int pconst_grdPickUp_ColIndex_CustomerInFo = 29;
        const int pconst_grdPickUp_ColIndex_ModifedBy = 30;
        const int pconst_grdPickUp_ColIndex_ModificationDate = 31;

        #endregion

        protected void grdPickUp_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPickUp.DataSource = (ViewState["PP_TPickUp_DataSet"] as DataSet);
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (ViewState["PP_TPickUp_DataSet"] != null)
                {
                    dtpFromDate.SelectedDate = null;
                    cmbCity.SelectedValue = "0";
                    cmbState.SelectedValue = "0";
                    cmbArea.SelectedValue = "0";
                    cmbStation.SelectedValue = "0";
                    cmbAgeing.SelectedValue = "0";
                    cmbDays.SelectedValue = "0";
                    cmbStatus.SelectedValue = "0";
                    txtEmployeeCode.Text = "";
                    hdfEmployeeID.Value = "";
                    txtEmployeeDescription.Text = "";
                    txtCustomerCode.Text = "";
                    hdfCustomerID.Value = "";
                    txtCustomerDescription.Text = "";
                    hdfCustomerBranchID.Value = "";
                    txtCustomerBranchCode.Text = "";
                    txtCustomerBranchDescription.Text = "";
                    (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdPickUp.Rebind();
                    lblRecordCount.Text = "";

                    cmbPickupAssign.SelectedValue = "0";
                    cmbAddress.SelectedValue = "0";
                    cmbContact.SelectedValue = "0";

                    grdContactInformation.DataSource = null;
                    grdContactInformation.DataBind();

                    grdAddressInformation.DataSource = null;
                    grdAddressInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    Fill_Combo();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, true, false);
                    cmbOU.SelectedValue = objLogin_Information.LoginOrganizationUnitID.ToString();

                    if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        cmbOU.Enabled = false;
                        (cmbOU.Items[cmbOU.SelectedIndex].FindControl("chkOU") as CheckBox).Checked = true;
                    }
                    else
                    {
                        if (cmbOU.Items.Count > 1)
                        {
                            for (int i = 0; i < cmbOU.Items.Count; i++)
                            {
                                (cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked = true;
                            }
                        }
                    }

                    if (cmbOU.Items.Count == 2)
                    {
                        //cmbOU.Enabled = false;
                        (cmbOU.Items[1].FindControl("chkOU") as CheckBox).Checked = true;
                    }

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    Set_Default_Value_In_Controls();
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Page_PP_TPickUp_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Edit_Delete_Column"] = true;
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdPickUp);
                    ViewState["PP_TPickUp_DataSet"] = SQL_MyDataSet_Detail_Information;
                    grdPickUp.DataSource = SQL_MyDataSet_Detail_Information.Copy();
                    grdPickUp.DataBind();

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    btnGetDetails_Click(null, null);


                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }


        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerBranchCode, txtCustomerBranchCode.ID, imgbtnCustomerBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
        }



        protected void cmbCustomerArea_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbArea.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbCity.SelectedValue, 1);
            }
            else
            {
                cmbState.Items.Clear();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        //protected void cmbArea_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    cmbArea.SelectedValue = "0";
        //    cmbArea.Text = "";
        //    cmbArea.Items.Clear();
        //    cmbStation.Items.Clear();
        //    if (cmbState.SelectedValue != "0")
        //    {
        //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbArea, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue, 1);
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbArea);
        //    }
        //    else
        //    {
        //        ajxmngr.Alert("Please Select State.");
        //        cmbState.SelectedValue = "0";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
        //    }
        //}



        protected void cmbState_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            cmbCity.SelectedValue = "0";
            cmbCity.Text = "";
            cmbCity.Items.Clear();
            cmbStation.Items.Clear();
            if (cmbState.SelectedValue != "0")
            {
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbState.SelectedValue, 1);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCity, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginUserID, cmbArea.SelectedValue, 2);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCity);
            }
            else
            {
                ajxmngr.Alert("Please Select State.");
                cmbState.SelectedValue = "0";
                cmbCity.Items.Clear();
                cmbStation.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbCity_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            cmbStation.SelectedValue = "0";
            cmbStation.Text = "";
            cmbStation.Items.Clear();
            if (cmbCity.SelectedValue != "0")
            {
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStation, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbCity.SelectedValue, 2);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginUserID, cmbArea.SelectedValue, 3);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStation);
            }
            else
            {
                ajxmngr.Alert("Please Select City.");
                cmbCity.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCity);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }


        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            cmbCity.SelectedValue = "0";
            cmbState.SelectedValue = "0";
            cmbArea.SelectedValue = "0";
            cmbStation.SelectedValue = "0";
            cmbAgeing.SelectedValue = "0";
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbArea, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginUserID, 0, 0);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, cmbArea.SelectedValue, 1);
            //Old //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbArea, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(3), Convert.ToInt32(objLogin_Information.LoginCompanyID), false);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 0);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbArea, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int varSelectedOUCount = 0;
            string varSelectedOU = "";

            for (int i = 0; i < cmbOU.Items.Count; i++)
            {
                if ((cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked == true)
                {
                    varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                    varSelectedOUCount++;
                }
            }

            if (varSelectedOU == "")
            {
                ajxmngr.Alert("Please Select OU");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                return;
            }

            Set_Grid_Value_From_DataSet_LabguruRequirements(objLogin_Information.LoginUserID,
                Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value.Trim()),
                Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                Convert.ToInt32(cmbArea.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbArea.SelectedValue),
                Convert.ToInt32(cmbState.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbState.SelectedValue),
                Convert.ToInt32(cmbCity.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCity.SelectedValue),
                Convert.ToInt32(cmbStation.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStation.SelectedValue),
                Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value.Trim()),
                Convert.ToInt32(cmbAgeing.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAgeing.SelectedValue),
                Convert.ToInt32(cmbStatus.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                Convert.ToInt32(cmbPickupAssign.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPickupAssign.SelectedValue),
                varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false,
                Convert.ToInt32(cmbDays.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDays.SelectedValue), false, true);

            if ((ViewState["PP_TPickUp_DataSet"] as DataSet) == null || (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp].Rows.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        //===============================================================

        private void Set_Grid_Value_From_DataSet_LabguruRequirements(int varLoginUserID, DateTime varFromdate, int varCustomerID, int varofficeID, int varArea, int varState, int varCity, int varStation, int varEmployeeID, int varAgeingID, int varStatusID, int PickUpAssign, string varSelectedOU,
            bool varAllOUs, int vardays, bool varFromPageLoad, bool varGetDetail)
        {
            try
            {
                if (Search_Detail_Information_PickUp(varLoginUserID, varFromdate, varCustomerID, varofficeID, varArea, varState, varCity, varStation, varEmployeeID, varAgeingID, varStatusID, PickUpAssign, varSelectedOU, varAllOUs, vardays, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPickUp.DataSource = (DataSet)ViewState["PP_TPickUp_DataSet"];
                    grdPickUp.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }



        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_PickUp(int varLoginUserID, DateTime varFromdate, int varCustomer, int varoffice, int varArea, int varState, int varCity, int varStation, int varEmployeeID, int varAgeingID, int varStatusID, int PickUpAssign, string varSelectedOU,
            bool varAllOUs, int vardays, bool varFromPageLoad, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdPickUp);
                if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_Information_PickUp(varLoginUserID, varFromdate, varCustomer, varoffice, varArea, varState, varCity, varStation, varEmployeeID, varAgeingID, varStatusID, PickUpAssign, varSelectedOU, varAllOUs, vardays);

                    ViewState["PP_TPickUp_DataSet"] = SQL_MyDataSet_Detail_Information;
                    if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        lblRecordCount.Visible = true;
                        lblRecordCount.Text = "No of Record(s) : " + SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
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
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(1);
            (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[0].Columns.RemoveAt(6);

            dt = (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[0].Copy();
            //dt = grdPickUp.DataSource;
            string FileName = "LabGuru_Requirements";
            string attachment = "attachment; filename=" + FileName + ".xls";
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.AddHeader("content-disposition", attachment);
            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
            string sTab = "";
            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                sTab = "\t";
            }
            HttpContext.Current.Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                sTab = "";
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();
        }

        protected void grdPickUp_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdPickUp_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdPickUp_Employee].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdPickUp_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtgrdEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdPickUp_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPickUp_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPickUp.ID);// ""

            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TPickUp_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdPickUp.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TPickUp].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdPickUp.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TPickUp].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdPickUp.ID)
                                {
                                    DataSet_Row[pconst_grdPickUp_Delete] = false;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TPickUp].Rows.Add(DataSet_Row);
                                }

                                ViewState["PP_TPickUp_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdPickUp.ID)
                                {
                                    DataSet_Row[pconst_grdPickUp_Edit] = true;
                                }
                                ViewState["PP_TPickUp_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdPickUp.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TPickUp_DataSet"];
                    if (e.Item.OwnerGridID == grdPickUp.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TPickUp].Rows[e.Item.ItemIndex][pconst_grdPickUp_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TPickUp].Rows[e.Item.ItemIndex][pconst_grdPickUp_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TPickUp].Rows[e.Item.ItemIndex][pconst_grdPickUp_Delete].ToString()));
                        ViewState["PP_TPickUp_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch
            {
                e.Canceled = true;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdPickUp_Employee)
                {
                    ajxmngr.Alert("Please provide Employee Code.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPickUp, varItemIndex, pconst_grdPickUp_Employee);
                }
                //if (varColumnUniqueName == pconst_grdPickUp_PickUPDoneDatetime)
                //{
                //    ajxmngr.Alert("Please provide PickUP Done Date Time.");
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPickUp, varItemIndex, pconst_grdPickUp_PickUPDoneDatetime);
                //}

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                    //if(Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocCode"]) == true)
                    //{
                    //    if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                    //    {
                    //        if ((bool)ViewState["ScreenInEditMode"] == true)
                    //        {
                    //            ViewState["RecordToBeDeleted"] = true;
                    //        }
                    //    }
                    //    else
                    //    {
                    //    }
                    //    ViewState["ConfirmationPostBack_RefDocCode"] = false;
                    //    hdfSoftwareSubComponentID.Value = "";
                    //}
                    if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocName"]) == true)
                    {
                        if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        {
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                ViewState["RecordToBeDeleted"] = true;
                            }

                        }
                        else
                        {

                        }
                        ViewState["ConfirmationPostBack_RefDocName"] = false;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Currency"]) == true)
                    {
                        if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                        {
                            Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote)] = null;
                        }
                        else
                        {
                        }
                        ViewState["ConfirmationPostBack_Currency"] = false;
                        hdfSoftwareSubComponentID.Value = "";

                    }
                    break;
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDescription);
                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(txtCustomerBranchCode);
                                                varControlArrayList.Add(txtCustomerBranchDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_19, varSearchComponent.Length);

                                                if (hdfCustomerBranchID.Value != "")
                                                {
                                                    if (hdfCustomerID.Value != "")
                                                    {

                                                    }
                                                    else
                                                    {

                                                    }
                                                    ViewState["CustomerID"] = hdfCustomerID.Value.ToString();
                                                    ViewState["CustomerCode"] = txtCustomerCode.Text.ToString();
                                                    ViewState["CustomerDescription"] = txtCustomerDescription.Text.ToString();
                                                }

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdPickUp.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPickUp_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdPickUp_Employee)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPickUp_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPickUp_EmployeeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPickUp_Employee].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPickUp_Contact].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                        hdfSoftwareSubComponentID.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdPickUp_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPickUp_Employee].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdPickUp_Employee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployeeDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                                }


                                            }
                                            Session["grdPickUp_Row"] = null;
                                            break;
                                        }
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerBranchCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerBranchID);
                                                varControlArrayList.Add(txtCustomerBranchCode);
                                                varControlArrayList.Add(txtCustomerBranchDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                                                {
                                                    DataRow My_DataRow;

                                                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpFromDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.Two);

                                                    ViewState["CustomerBranchID"] = hdfCustomerBranchID.Value.ToString();
                                                    ViewState["CustomerBranchCode"] = txtCustomerBranchCode.Text.ToString();
                                                    ViewState["CustomerBranchDescription"] = txtCustomerBranchDescription.Text.ToString();
                                                }

                                            }
                                            break;
                                        }
                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                        }
                        break;
                    }
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPickUp_Row"];
            ViewState["ImageButtonClicked"] = true;

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                //if (varGridSearchComponent[3] == pconst_grdPickUp_Employee.Remove(pconst_grdPickUp_Employee.IndexOf("#")) && Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtgrdEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPickUp_Employee].Controls[0] as TextBox), e);
                }
            }
        }

        protected void grdPickUp_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPickUp, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdPickUp);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPickUp, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdPickUp_Code].Controls[0] as TextBox), (item[pconst_grdPickUp_EmployeeCode].Controls[0] as TextBox));
                (item[pconst_grdPickUp_Customer].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPickUp_Customer].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPickUp_Code].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPickUp_Code].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPickUp_Office].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPickUp_Office].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPickUp_City].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPickUp_City].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPickUp_Station].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPickUp_Station].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPickUp_State].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPickUp_State].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdPickUp_Area].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPickUp_Area].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdPickUp_PickUPDatetime].Controls[0] as TextBox).Enabled = false;
                //(item[pconst_grdPickUp_PickUPDatetime].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdPickUp_PickUPDatetime1].Controls[0] as TextBox).Enabled = false;
                //(item[pconst_grdPickUp_PickUPDatetime1].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPickUp_OUDescription].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdPickUp_OUDescription].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPickUp_PickNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPickUp_PickNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                //(item[pconst_grdPickUp_CreationDate].Controls[0] as TextBox).Enabled = false;
                //(item[pconst_grdPickUp_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPickUp_Ageing].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPickUp_Ageing].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPickUp_Contact].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdPickUp_Contact].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdPickUp_Manual].Controls[0] as CheckBox).Enabled = false;
                (item[pconst_grdPickUp_Manual].Controls[0] as CheckBox).BorderStyle = BorderStyle.None;



                (item[pconst_grdPickUp_PickUPDoneDatetime].Controls[0] as RadDateTimePicker).DateInput.DateFormat = "dd-MM-yyyy hh:mm tt";
                (item[pconst_grdPickUp_PickUPDoneDatetime].Controls[0] as RadDateTimePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy hh:mm tt";
                (item[pconst_grdPickUp_PickUPDoneDatetime].Controls[0] as RadDateTimePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                if ((item[pconst_grdPickUp_PickUPDone].Controls[0] as CheckBox).Checked == true)
                {
                    (item[pconst_grdPickUp_Employee].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdPickUp_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                if ((item[pconst_grdPickUp_PickUPDone].Controls[0] as CheckBox).Checked == true)
                {
                    if ((item[pconst_grdPickUp_CreationDate].Controls[0] as TextBox).ToString() == "")
                    {
                        ajxmngr.Alert("Please provide PickUP Done Date Time.");
                    }
                }
            }
        }


        protected void grdPickUp_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSoftwareSubComponentID.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                ViewState["Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Edit_Delete_Column"] = true;
                        grdPickUp.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TPickUp_DataSet"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdPickUp.EditItems.Count != 0) || (grdPickUp.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdPickUp.Rebind();
                    }
                }
            }
        }

        protected void grdPickUp_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdPickUp.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPickUp, (ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp], pconst_grdPickUp_Edit, pconst_grdPickUp_Delete, i);

                }
                ViewState["Edit_Delete_Column"] = false;

            }
        }



        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varID = 0;
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        varID = objWS_ProductionPlanning.PP_TPickUp_Save_Information(Session, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (ViewState["PP_TPickUp_DataSet"] as DataSet));

                        if (varID == 0)
                        {

                            if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                            {
                                try
                                {
                                    FireBaseActivity((ViewState["PP_TPickUp_DataSet"] as DataSet), "Pickup", "", 3181);
                                }
                                catch
                                {

                                    throw;
                                }
                            }

                            int varSelectedOUCount = 0;
                            string varSelectedOU = "";

                            for (int i = 0; i < cmbOU.Items.Count; i++)
                            {
                                if ((cmbOU.Items[i].FindControl("chkOU") as CheckBox).Checked == true)
                                {
                                    varSelectedOU = varSelectedOU + "," + (cmbOU.Items[i].FindControl("lblCode") as Label).Text;
                                    varSelectedOUCount++;
                                }
                            }

                            if (varSelectedOU == "")
                            {
                                ajxmngr.Alert("Please Select OU");
                                return;
                            }


                            Set_Grid_Value_From_DataSet_LabguruRequirements(objLogin_Information.LoginUserID,
                            Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value.Trim()),
                            Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value),
                            Convert.ToInt32(cmbArea.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbArea.SelectedValue),
                            Convert.ToInt32(cmbState.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbState.SelectedValue),
                            Convert.ToInt32(cmbCity.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCity.SelectedValue),
                            Convert.ToInt32(cmbStation.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStation.SelectedValue),
                            Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value.Trim()),
                            Convert.ToInt32(cmbAgeing.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAgeing.SelectedValue),
                            Convert.ToInt32(cmbStatus.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                            Convert.ToInt32(cmbPickupAssign.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPickupAssign.SelectedValue),
                            varSelectedOU.Substring(1), objLogin_Information.LoginOrganizationUnitID == 0 ? cmbOU.Items.Count == varSelectedOUCount ? true : false : false,
                            Convert.ToInt32(cmbDays.SelectedValue == "0" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDays.SelectedValue), false, true);
                            ajxmngr.Alert("Record Saved Successfully");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                        }

                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TPickUp_DataSet"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if ((grdPickUp.EditItems.Count != 0) || (grdPickUp.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPickUp);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TPickUp_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TPickUp], pconst_grdPickUp_CustomerID, pconst_grdPickUp_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPickUp);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPickUp_PickUPDatetime].ToString() != "" && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickUPDoneDatetime"].ToString() != "")
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPickUp_Edit].ToString()) == true && Convert.ToDateTime(Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPickUp_PickUPDatetime]).ToString("dd-MM-yyyy hh:mm tt")) > Convert.ToDateTime(Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickUPDoneDatetime"]).ToString("dd-MM-yyyy hh:mm tt")))
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPickUp_Edit].ToString()) == true && Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPickUp_PickUPDatetime]) > Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PickUPDoneDatetime"]))
                        //{
                        //    ajxmngr.Alert("PickUp Date Time is Less then PickUp Done Date Time");
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPickUp_Edit].ToString()) == true && Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPickUp_PickUPDone]) == 0)
                        //{
                        //    ajxmngr.Alert("Please Select Pickup Done");
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        //if (Convert.ToDateTime(Convert.ToDateTime((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPickUp_PickUPDoneDatetime].ToString())).ToString("dd-MM-yyyy hh:mm tt")).Date > Convert.ToDateTime((objLogin_Information.ServerDate).ToString("dd-MM-yyyy hh:mm tt")).Date)
                        if (Convert.ToDateTime((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPickUp_PickUPDoneDatetime].ToString())).Date > Convert.ToDateTime((objLogin_Information.ServerDate)).Date)
                        {
                            ajxmngr.Alert("Pick Up Done DateTime Can not be Future Date.");
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPickUp);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void lnkbtnCaseDetails_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varRequirementID;
            if ((item["RequirementID"]).Text.ToString() != "&nbsp;")
            {
                varRequirementID = Convert.ToInt32((item["RequirementID"]).Text.ToString() == "" ? BL_Common.Common.Const_Zero_Value : Convert.ToInt32((item["RequirementID"]).Text.ToString()));
                if (varRequirementID != 0)
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ScanRx('" + varRequirementID + "');", true);
                }
            }
            else
            {
                ajxmngr.Alert("Please Fill Requirement Details First");
            }

        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            int varOU = objLogin_Information.LoginOrganizationUnitID;
            if (varOU != 0)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Dental_Lab);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            }
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            hdfCustomerBranchID.Value = My_DataRow["BranchID"].ToString();
            txtCustomerBranchCode.Text = My_DataRow["BranchCode"].ToString();
            txtCustomerBranchDescription.Text = My_DataRow["Branch"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfCustomerID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }


            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void txtCustomerBranchCode_OnTextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
            {
                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerBranchCode.Text.Trim(), 0, false, 0, true);
                hdfCustomerBranchID.Value = My_DataRow["ID"].ToString();
                txtCustomerBranchCode.Text = My_DataRow["Code"].ToString();
                txtCustomerBranchDescription.Text = My_DataRow["Description"].ToString();



                ViewState["CustomerBranchID"] = hdfCustomerBranchID.Value.ToString();
                ViewState["CustomerBranchCode"] = txtCustomerBranchCode.Text.ToString();
                ViewState["CustomerBranchDescription"] = txtCustomerBranchDescription.Text.ToString();

                if (Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value) != 0)
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, txtCustomerBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerBranchCode.ID, out My_DataRow, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerBranchID.Value), txtCustomerBranchCode.Text.Trim(), Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, dtpFromDate.SelectedDate.ToString()))), BL_Common.Common.Enum_SituationID.Two);
                }
                else
                {

                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_TSaleOrder_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        protected void imgbtnCustomerBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerBranchCode_OnTextChanged(sender, e);
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow
                 , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(cmbOU.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOU.SelectedValue), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);

        }
        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }
        protected void txtgrdEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPickUp_Employee.ToString()), out My_DataRow
               , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(cmbOU.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOU.SelectedValue), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);


            (varGridEditableItem[pconst_grdPickUp_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPickUp_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPickUp_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdPickUp_Contact].Controls[0] as TextBox).Text = My_DataRow["ContactNumber"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdPickUp_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPickUp_Employee].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdPickUp_Employee].Controls[0] as TextBox));
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void lnkbtnCustomerInFo_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnviewCart = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnviewCart.NamingContainer;
            int varOfficeID = 0;
            string varContactNo;
            if (item.IsInEditMode == false)
            {
                varOfficeID = Convert.ToInt32((item[pconst_grdPickUp_OfficeID]).Text);
                varContactNo = (item[pconst_grdPickUp_Contact]).Text;
            }
            else
            {
                varOfficeID = Convert.ToInt32((item[pconst_grdPickUp_OfficeID].Controls[0] as RadNumericTextBox).Text);
                varContactNo = (item[pconst_grdPickUp_Contact].Controls[0] as TextBox).Text;
            }
            btnSendSMS.ToolTip = varContactNo;
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                     BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                     BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                     1, varOfficeID, 0, false, true, false, true);
            ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                   BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                   BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                   1, varOfficeID, 0, false, true, false, true);
            ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
            Search_Detail_Information_For_ClassInformation(varOfficeID);
            tltpDataOffice.Show();
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation(int varOfficeID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0,
                varOfficeID, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info));
                grdContactInformation.DataSource = SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                grdContactInformation.DataBind();

                grdAddressInformation.DataSource = SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.DataBind();
                ViewState["CustomerAddrees"] = SQL_MyDataSet_Info_Information; //SQL_MyDataSet_Info_Information.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));


                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "display", "DisplayPrintButtons();", true);

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        protected void btnSendSMS_Click(object sender, EventArgs e)
        {

            if (btnSendSMS.ToolTip == "" || btnSendSMS.ToolTip == "&nbsp;")
            {
                ajxmngr.Alert("Delivery Boy Mobile No. is not available to send SMS");
                return;
            }
            if (btnSendSMS.ToolTip.Length != 10)
            {
                ajxmngr.Alert("Delivery Boy Mobile No. is not proper");
                return;
            }
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TPickUp_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varOfficeCode = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPickUp_Office].ToString();
            int varOfficeID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPickUp_OfficeID]);
            int varGroupCustomerID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0][pconst_grdPickUp_CustomerID]);
            int varSoftwareSubComponentID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp);
            if (ViewState["CustomerAddrees"] != null)
            {
                string SMSMessageTemplate = "";
                DataRow[] dr = (ViewState["CustomerAddrees"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                for (int i = 0; i < dr.Length; i++)
                {
                    if (SMSMessageTemplate != "")
                    {
                        SMSMessageTemplate = SMSMessageTemplate + "\n" + dr[i]["Charvalue"].ToString();
                    }
                    else
                    {
                        SMSMessageTemplate = SMSMessageTemplate + dr[i]["Charvalue"].ToString();
                    }
                }


                BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                objSMSTransactionDTO.TransactionNumber = varOfficeCode;
                objSMSTransactionDTO.CustomerID = varGroupCustomerID;
                objSMSTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                objSMSTransactionDTO.SituationDescription = "Pickup Address";
                objSMSTransactionDTO.ScheduledOn = DateTime.Now;
                objSMSTransactionDTO.SMSTypeID = 3;// send Customer address for pick to delivery boy.
                objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                objSMSTransactionDTO.SentStatus = false;
                objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                objSMSTransactionDTO.SituationCode = (short)varSoftwareSubComponentID;
                objSMSTransactionDTO.BranchID = 0;
                objSMSTransactionDTO.JobEntryNo = btnSendSMS.ToolTip;
                objSMSTransactionDTO.DoctorID = 0;
                objSMSTransactionDTO.IsGroupCustomer = false;

                BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);
            }
        }
        protected void lnkbtnManual_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_Manual('" + 0 + "');", true);

            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        protected void cmbArea_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            cmbState.SelectedValue = "0";
            cmbState.Text = "";
            cmbState.Items.Clear();
            cmbStation.Items.Clear();
            cmbCity.Items.Clear();
            if (cmbArea.SelectedValue != "0")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbState, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_TPickUp, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginUserID, cmbArea.SelectedValue, 1);
                //cmbArea.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbState);
            }
            else
            {
                ajxmngr.Alert("Please Select Area.");
                cmbState.SelectedValue = "0";
                cmbCity.Items.Clear();
                cmbArea.SelectedValue = "0";
                cmbStation.SelectedValue = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbArea);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }
        public void FireBaseActivity(DataSet DS, string varRoute, string varTransactionNo, int SSCID)
        {
            for (int j = 0; j < DS.Tables[0].Rows.Count; j++)
            {
                if (Convert.ToBoolean(DS.Tables[0].Rows[j][pconst_grdPickUp_Delete]) == false)
                {
                    DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile(Convert.ToString(DS.Tables[0].Rows[j]["EmployeeCode"]), SSCID, 0, "", null, "");
                    if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                    {
                        for (int i = 0; i < PendingNotification_Mobile.Tables[0].Rows.Count; i++)
                        {
                            try
                            {
                                BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
                                Message_DTP_new.ServerKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["ServerKey"]);
                                Message_DTP_new.To = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["PlayersID"]);
                                Message_DTP_new.Page = varRoute;
                                Message_DTP_new.Params = Convert.ToString(varTransactionNo);
                                Message_DTP_new.Text = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"]);
                                Message_DTP_new.Badge = 0;
                                Message_DTP_new.Title = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Title"]);
                                Message_DTP_new.OnlyData = false;
                                Message_DTP_new.Sound = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Sound"]);
                                Message_DTP_new.DeviceOS = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["DeviceOS"]);

                                Message_DTP_new.URL = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["URL"]);
                                Message_DTP_new.OneSignalAppID = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["OneSignalAppID"]);
                                Message_DTP_new.RESTAPIKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["RESTAPIKey"]);

                                int varLoginTypeID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["LoginTypeID"]);
                                string varParent = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Parent"]);
                                string varChild = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Child"]);
                                int varBranchID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["BranchID"]);
                                string varDoctor = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Doctor"]);
                                int varQuery = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Query"]);
                                int varPickup = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Pickup"]);
                                int varCase = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Case"]);
                                int varTotal = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Total"]);
                                int varUserID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["UserID"]);

                                ScriptManager.RegisterStartupScript(this, this.GetType(), "FireBase" + i.ToString(), "Set_Badge_Count('Case','" + varChild + "'," + varPickup + "," + varQuery + "," + varCase + "," + varTotal + ");", true);

                                Message_DTP_new.Badge = varTotal;

                                if (Message_DTP_new.To != "" && Convert.ToBoolean(PendingNotification_Mobile.Tables[0].Rows[i]["Alert_Pickup"].ToString()) == true)
                                {
                                    //<<<<<< one signal
                                    try
                                    {
                                        string responseLine1 = new BL_Common.Form_Common_Method().OneSignal_notification(Message_DTP_new);
                                    }
                                    catch (Exception)
                                    {
                                    }
                                }

                                //if (Message_DTP_new.To != "")
                                //{
                                //    if (Message_DTP_new.DeviceOS.ToUpper() == "ANDROID")
                                //    {
                                //        Message_DTP_new.Badge = varTotal;
                                //        try
                                //        {
                                //            Message_DTP_new.OnlyData = true;
                                //            new BL_Common.MobileApp().SendNotification_badge(Message_DTP_new);
                                //        }
                                //        catch (Exception)
                                //        {
                                //        }
                                //        try
                                //        {
                                //            Message_DTP_new.OnlyData = false;
                                //            new BL_Common.MobileApp().SendNotification_Message(Message_DTP_new);
                                //        }
                                //        catch (Exception)
                                //        {
                                //        }
                                //    }
                                //    else
                                //    {
                                //        try
                                //        {
                                //            Message_DTP_new.Badge = varTotal;
                                //            Message_DTP_new.OnlyData = false;
                                //            new BL_Common.MobileApp().SendNotification_Message_IOS(Message_DTP_new);
                                //        }
                                //        catch (Exception)
                                //        {
                                //        }
                                //    }
                                //}
                            }
                            catch (Exception)
                            {
                            }
                        }
                    }
                }
            }
        }
    }
}
