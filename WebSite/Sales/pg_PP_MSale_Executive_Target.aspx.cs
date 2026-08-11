using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_PP_MSale_Executive_Target : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #region Varibles_Declaration

        WS_MetaCube.WS_HR objWS_HR;


        const byte pconstDataSet_Table_hr_MEmployeePerformanceBonus = 0;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdEmployeeInformation_Edit = "Edit";
        const string pconst_grdEmployeeInformation_TargetID = "TargetID";
        const string pconst_grdEmployeeInformation_SaleID = "SaleID";
        const string pconst_grdEmployeeInformation_Month = "Month#";
        const string pconst_grdEmployeeInformation_Year = "Year#";
        const string pconst_grdEmployeeInformation_LastFinancialYearTarget = "LastFinancialYearTarget";
        const string pconst_grdEmployeeInformation_CurrentFinancialYearTarget = "CurrentFinancialYearTarget";
        const string pconst_grdEmployeeInformation_ProductCagetoryWiseTarget = "ProductCagetoryWiseTarget";
        const string pconst_grdEmployeeInformation_Remark = "Remark";
        const string pconst_grdEmployeeInformation_Createdby = "Createdby";
        const string pconst_grdEmployeeInformation_CreationDate = "CreationDate";
        const string pconst_grdEmployeeInformation_Modificationby = "Modificationby";
        const string pconst_grdEmployeeInformation_ModificationDate = "ModificationDate";

        const int pconst_grdEmployeeInformation_ColIndex_Edit = 0;
        const int pconst_grdEmployeeInformation_ColIndex_TargetID = 1;
        const int pconst_grdEmployeeInformation_ColIndex_SaleID = 2;
        const int pconst_grdEmployeeInformation_ColIndex_Month = 3;
        const int pconst_grdEmployeeInformation_ColIndex_Year = 4;
        const int pconst_grdEmployeeInformation_ColIndex_LastFinancialYearTarget = 5;
        const int pconst_grdEmployeeInformation_ColIndex_CurrentFinancialYearTarget = 6;
        const int pconst_grdEmployeeInformation_ColIndex_ProductCagetoryWiseTarget = 7;
        const int pconst_grdEmployeeInformation_ColIndex_Remark = 8;
        const int pconst_grdEmployeeInformation_ColIndex_Createdby = 9;
        const int pconst_grdEmployeeInformation_ColIndex_CreationDate = 10;
        const int pconst_grdEmployeeInformation_ColIndex_Modificationby = 11;
        const int pconst_grdEmployeeInformation_ColIndex_ModificationDate = 12;

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdSaleTargetDetailInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTargetDetailInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTargetDetailInformation.ID);
        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Sale_Executive_Target"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdEmployeeInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["Sale_Executive_Target"] as DataSet).Tables[0], pconst_grdEmployeeInformation_Month, pconst_grdEmployeeInformation_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdEmployeeInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Sale_Executive_Target"] as DataSet).Tables[0], pconst_grdEmployeeInformation_ColIndex_EmployeeID, pconst_grdEmployeeInformation_ColIndex_Delete, false, pconst_grdEmployeeInformation_ColIndex_Employee, pconst_grdEmployeeInformation_ColIndex_Month, pconst_grdEmployeeInformation_ColIndex_Year) == false)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdEmployeeInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                //{
                //    int varPerformanceBonusID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PerformanceBonusID"].ToString());
                //    int varEmployeeID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"].ToString());

                //    if ((varPerformanceBonusID == 0 || (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                //       && varEmployeeID != 0)
                //    {
                //        //bool varIsExists = objWS_HR.Check_hr_MEmployeePerformanceBonus_Date(
                //        //   varPerformanceBonusID, varEmployeeID, varFromYear, varFromMonth, varToYear, varToMonth, 0
                //        //);

                //        //if (varIsExists == true)
                //        //{
                //        //    ajxmngr.Alert("Selected From Date and To Date has been already added.");
                //        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, i, pconst_grdEmployeeInformation_Year, true);
                //        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        //}                        
                //    }
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["hr_MEmployeePerformanceBonus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["hr_MEmployeePerformanceBonus_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeInformation);
                    ViewState["Sale_Executive_Target"] = SQL_MyDataSet_Detail_Information;
                    Session["Sale_Executive_Target_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromClearScreen == true)
                {
                    (ViewState["Sale_Executive_Target"] as DataSet).Tables[0].Rows.Clear();
                    Session["Sale_Executive_Target_Original"] = (ViewState["Sale_Executive_Target"] as DataSet).Copy();
                }
                else
                {
                    decimal varLastYearSale = 0;

                    objWS_HR = new WS_MetaCube.WS_HR();
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Sale_Executive_Target_Search_Detail_Information(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                        Convert.ToInt32(cmbCalendar.SelectedValue), 0, 0, "", Convert.ToInt32(ViewState["SituationID"]),
                        Convert.ToInt32(cmbPreviousCalendar.SelectedValue), Convert.ToDecimal(txtGrowth.Text == "" ? "0" : txtGrowth.Text),
                        out varLastYearSale
                        , Convert.ToInt32(cmbSalesTargetType.SelectedValue));

                    lblsetSale.Text = varLastYearSale.ToString();

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        ViewState["Sale_Executive_Target"] = SQL_MyDataSet_Detail_Information;
                        Session["Sale_Executive_Target_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        txtGrowth.Enabled = false;
                        btncalculatesavetaget.Enabled = false;
                        txtGrowth.Text = "";
                    }
                    else
                    {
                        ViewState["Sale_Executive_Target"] = SQL_MyDataSet_Detail_Information;
                        Session["Sale_Executive_Target_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        txtGrowth.Enabled = true;
                        btncalculatesavetaget.Enabled = true;
                        ajxmngr.Alert("Target details not found for current financial year.Calculate and Save Target.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGrowth);
                    }
                }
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, bool varFromClearScreen)
        {
            try
            {

                if (Search_Detail_Information(varFromPageLoad, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeInformation);
                    grdEmployeeInformation.DataSource = (DataSet)ViewState["Sale_Executive_Target"];
                    grdEmployeeInformation.DataBind();

                    if (((DataSet)ViewState["Sale_Executive_Target"] != null) && ((ViewState["Sale_Executive_Target"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)ViewState["Sale_Executive_Target"]).IsInitialized != false))
                    {
                        ViewState["ScreenInEditMode"] = true;
                        Set_Operation_Button();
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                        Set_Operation_Button();
                    }

                }
            }
            catch (Exception exx)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion


        #region Clear_Page_Control

        private void Clear_Page_Control()
        {

            try
            {
                //*** Screen wise changes
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                hdfEmployeeID.Value = "";



                txtEmployee.Text = "";
                txtEmployeeCode.Text = "";
                ViewState["SituationID"] = 0;

                cmbPreviousCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
                cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
                cmbSalesTargetType.SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.SalePerson).ToString();
                lblEmployee.Text = "Sale Person";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeInformation);
                Set_Grid_Value_From_DataSet(false, true);
                lblsetSale.Text = "";
            }
            catch (Exception ex)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }

        #endregion

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCodeHeader_TextChanged(sender, e);
        }
        protected void txtEmployeeCodeHeader_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int varSalesTargetTypeID = Convert.ToInt32(cmbSalesTargetType.SelectedValue);

            if (varSalesTargetTypeID == Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.SalePerson))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                  (byte)BL_Common.Common.Enum_SituationID.Three, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            }
            else if (varSalesTargetTypeID == Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.DigitalDentist))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                 (byte)BL_Common.Common.Enum_SituationID.Sixteen, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            }
            else if (varSalesTargetTypeID == Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.SaleZone))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                 (byte)BL_Common.Common.Enum_SituationID.Seventeen, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);

            }
            else
            {
                ajxmngr.Alert("Target Type not found. Contact to Administrator.");
                return;
            }
            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeeID.Value != "")
            {
                //Set_Grid_Value_From_DataSet(false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                Set_Grid_Value_From_DataSet(false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    ViewState["EmployeeID"] = 0;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.hr_MEmployeePerformanceBonus, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["hr_MEmployeePerformanceBonus_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["SituationID"] = 0;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(3), Convert.ToInt32(objLogin_Information.LoginCompanyID), false);
                    cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPreviousCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(3), Convert.ToInt32(objLogin_Information.LoginCompanyID), false);
                    cmbPreviousCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSalesTargetType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_SalesTargetType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, false);
                    cmbSalesTargetType.SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.SalePerson).ToString();
                    lblEmployee.Text = "Sale Person";

                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(true, false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeInformation, null);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                //string varUOMGroupCode;
                int varError_Number = 0;

                try
                {
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_ProductionPlanning.Target_Save_Detail_Information((ViewState["Sale_Executive_Target"] as DataSet), Convert.ToInt32(cmbCalendar.SelectedValue), Convert.ToInt32(cmbSalesTargetType.SelectedValue));

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        Set_Grid_Value_From_DataSet(false, false);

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
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_HR = null;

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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value) == 0)
            {
                int varSalesTargetTypeID = Convert.ToInt32(cmbSalesTargetType.SelectedValue);
                if (varSalesTargetTypeID == Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.SalePerson))
                {
                    ajxmngr.Alert("Please Provide Sale Person...");
                }
                else if (varSalesTargetTypeID == Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.DigitalDentist))
                {
                    ajxmngr.Alert("Please Provide Digital Dentist...");
                }
                else
                {
                    ajxmngr.Alert("Please Provide Sale Zone...");

                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            ViewState["SituationID"] = 0;
            Set_Grid_Value_From_DataSet(false, false);
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdEmployeeInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdEmployeeInformation.Items.Count; i++)
                {
                    //BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdEmployeeInformation, (ViewState["Sale_Executive_Target"] as DataSet).Tables[pconstDataSet_Table_hr_MEmployeePerformanceBonus], pconst_grdEmployeeInformation_Edit, pconst_grdEmployeeInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdEmployeeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeInformation.DataSource = (DataSet)ViewState["Sale_Executive_Target"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdEmployeeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdEmployeeInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdEmployeeInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdEmployeeInformation_LastFinancialYearTarget].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdEmployeeInformation_LastFinancialYearTarget].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdEmployeeInformation_CurrentFinancialYearTarget].Controls[0] as RadNumericTextBox).ReadOnly = true;
                //(item[pconst_grdEmployeeInformation_CurrentFinancialYearTarget].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;


                (item[pconst_grdEmployeeInformation_Month].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdEmployeeInformation_Month].Controls[0] as RadComboBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdEmployeeInformation_Year].Controls[0] as RadComboBox).Enabled = false;
                (item[pconst_grdEmployeeInformation_Year].Controls[0] as RadComboBox).BorderStyle = BorderStyle.None;


                if ((item[pconst_grdEmployeeInformation_Year].Controls[0] as RadComboBox).SelectedValue == "" || (item[pconst_grdEmployeeInformation_Year].Controls[0] as RadComboBox).SelectedValue == "2000")
                {
                    (item[pconst_grdEmployeeInformation_Year].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.ServerDate.Year.ToString();
                }
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdEmployeeInformation_CurrentFinancialYearTarget].Controls[0] as RadNumericTextBox), (item[pconst_grdEmployeeInformation_Remark].Controls[0] as TextBox));


                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, false, pconst_grdEmployeeInformation_CurrentFinancialYearTarget, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            }
            if (e.Item is GridCommandItem)
            {
                //hdfFixedColumnText1.Value = grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_EmployeeCode].UniqueName + "," + grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Employee].UniqueName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdEmployeeInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["EmployeeInformation"] = e;

            }
        }

        //Grid New Code
        protected void grdEmployeeInformation_ItemCommand(object source, GridCommandEventArgs e)
        {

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
                ViewState["Sale_Executive_Target"] = null;
                ViewState["Sale_Executive_Target"] = (Session["Sale_Executive_Target_Original"] as DataSet).Copy();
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
                    if (grdEmployeeInformation.EditItems.Count != 0 || grdEmployeeInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    //if (Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value) == 0)
                    //{
                    //    ajxmngr.Alert("Please Provide Employee.");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    //    e.Canceled = true;
                    //    return;
                    //}
                }
            }

            if (e.CommandName == RadGrid.CancelCommandName)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Sale_Executive_Target"];
                ViewState["Sale_Executive_Target"] = SQL_MyDataSet_Detail_Information;
            }

        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                if (varColumnUniqueName == pconst_grdEmployeeInformation_CurrentFinancialYearTarget)
                {
                    ajxmngr.Alert("Please Provide Current Financial Year Target.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_CurrentFinancialYearTarget, false);
                }

                if (varColumnUniqueName == pconst_grdEmployeeInformation_Month)
                {
                    ajxmngr.Alert("Please Select From Month");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_Month, false);
                }
                if (varColumnUniqueName == pconst_grdEmployeeInformation_Year)
                {
                    ajxmngr.Alert("Please Select From Year");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdEmployeeInformation, varItemIndex, pconst_grdEmployeeInformation_Year, false);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Sale_Executive_Target"];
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
                                //DataSet_Row[pconst_grdEmployeeInformation_Delete] = false;
                                DataSet_Row[pconst_grdEmployeeInformation_TargetID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                            }
                            else
                            {
                                //if (BL_Common.Form_Common_Method.Check_amount_Target(Convert.ToInt32(DataSet_Row.ItemArray[1]), Convert.ToInt32(DataSet_Row.ItemArray[3]), Convert.ToInt32(DataSet_Row.ItemArray[4]), 0, Convert.ToDecimal(DataSet_Row.ItemArray[6])) != Convert.ToDecimal(DataSet_Row.ItemArray[6]))
                                //{
                                //    e.Canceled = true;
                                //    ajxmngr.Alert("Current Fin.Year Target For Selected Month should be same as Product Cagetory Wise Target");
                                //    ViewState["Sale_Executive_Target"] = SQL_MyDataSet_Detail_Information;
                                //    return;
                                //}
                                DataSet_Row[pconst_grdEmployeeInformation_Edit] = true;
                                ViewState["Sale_Executive_Target"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdEmployeeInformation.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Sale_Executive_Target"];
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdEmployeeInformation_Delete].ToString()));
                    ViewState["Sale_Executive_Target"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception r)
            {
                ajxmngr.Alert(r.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.hr_MEmployeePerformanceBonus);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployee);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "")
                                                {
                                                    //Set_Grid_Value_From_DataSet(false, false);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    Set_Grid_Value_From_DataSet(false, true);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }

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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["EmployeeInformation"];

                }
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
        protected void dsFromMonthID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFromMonthID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current);
        }
        protected void dsFromYearID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFromYearID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Year);
        }
        protected void dsToMonthID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsToMonthID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current);
        }
        protected void dsToYearID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsToYearID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Year);
        }

        protected void cmbCalendar_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Set_Grid_Value_From_DataSet(false, false);
        }

        protected void btncalculatesavetaget_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value) == 0)
            {
                int varSalesTargetTypeID = Convert.ToInt32(cmbSalesTargetType.SelectedValue);

                if (varSalesTargetTypeID == Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.SalePerson))
                {
                    ajxmngr.Alert("Please Provide Sale Person...");
                }
                else if (varSalesTargetTypeID == Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.DigitalDentist))
                {
                    ajxmngr.Alert("Please Provide Digital Dentist...");
                }
                else
                {
                    ajxmngr.Alert("Please Provide Sale Zone...");

                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            ViewState["SituationID"] = 1;
            Set_Grid_Value_From_DataSet(false, false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
        }

        protected void lnkbtnPCWT_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;

                int varTargetID = Convert.ToInt32((item[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_TargetID].UniqueName].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_TargetID].UniqueName].Controls[0] as RadNumericTextBox).Text);
                string varYear = Convert.ToString((item[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Year].UniqueName].Controls[0] as RadComboBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Year].UniqueName].Controls[0] as RadComboBox).Text);
                string varMonth = Convert.ToString((item[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Month].UniqueName].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Month].UniqueName].Controls[0] as RadComboBox).SelectedValue);
                string varMonthName = Convert.ToString((item[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Month].UniqueName].Controls[0] as RadComboBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_Month].UniqueName].Controls[0] as RadComboBox).Text);
                decimal varAmount = Convert.ToDecimal((item[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_CurrentFinancialYearTarget].UniqueName].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[grdEmployeeInformation.Columns[pconst_grdEmployeeInformation_ColIndex_CurrentFinancialYearTarget].UniqueName].Controls[0] as TextBox).Text);
                int varSalePersonID = Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value);
                // varYear = Convert.ToInt32(item["Year"].Text);
                //int varTargetID = Convert.ToInt32(item["TargetID"].Text);
                //string varMonth = Convert.ToString(item["Month"].Text);
                //string varYear = Convert.ToString(item["Year"].Text);
                //decimal varAmount = Convert.ToDecimal(item["CurrentFinancialYearTarget"].Text);
                int varCalendarID = Convert.ToInt32(cmbCalendar.SelectedValue);
                int varPreviousCalendarID = Convert.ToInt32(cmbPreviousCalendar.SelectedValue);

                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_PCWT('" + varTargetID + "','" + varMonth + "','" + varYear + "','" + varAmount + "','" + varCalendarID + "','" + varMonthName + "','" + varSalePersonID + "','" + varPreviousCalendarID + "');", true);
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

        protected void cmbSalesTargetType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            int varSalesTargetTypeID = Convert.ToInt32(cmbSalesTargetType.SelectedValue);
            hdfEmployeeID.Value = "";
            txtEmployeeCode.Text = "";
            txtEmployee.Text = "";
            if (varSalesTargetTypeID == Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.SalePerson))
            {
                lblEmployee.Text = "Sale Person";
            }
            else if (varSalesTargetTypeID == Convert.ToInt32(BL_Common.Common.Enum_Auto_PP_SalesTargetType.DigitalDentist))
            {
                lblEmployee.Text = "Digital Dentist";
            }
            else
            {
                lblEmployee.Text = "Sale Zone";

            }
        }
    }
}
