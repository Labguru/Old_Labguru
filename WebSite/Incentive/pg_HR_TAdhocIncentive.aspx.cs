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

namespace DentaSoft.HR
{
    public partial class pg_HR_TAdhocIncentive : System.Web.UI.Page
    {

        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdBlankSpace = "&nbsp;";

        const string pconst_grdAllowanceAdjustment_Edit = "Edit";
        const string pconst_grdAllowanceAdjustment_Delete = "Delete";
        const string pconst_grdAllowanceAdjustment_EmployeeAdhocIncentiveID = "EmployeeAdhocIncentiveID";
        const string pconst_grdAllowanceAdjustment_IncentiveTypeID = "IncentiveTypeID#";
        const string pconst_grdAllowanceAdjustment_EmployeeID = "EmployeeID#";
        const string pconst_grdAllowanceAdjustment_Code = "Code";
        const string pconst_grdAllowanceAdjustment_Employee = "Employee";
        const string pconst_grdAllowanceAdjustment_Date = "Date#";
        const string pconst_grdAllowanceAdjustment_IncentiveAmount = "Incentive#";
        const string pconst_grdAllowanceAdjustment_Remark = "Remark#";
        const string pconst_grdAllowanceAdjustment_IsVerified = "IsVerified";
        const string pconst_grdAllowanceAdjustment_CreatedBy = "CreatedBy";
        const string pconst_grdAllowanceAdjustment_CreationDate = "CreationDate";
        const string pconst_grdAllowanceAdjustment_ModifyByID = "ModifyBy";
        const string pconst_grdAllowanceAdjustment_ModificationDate = "ModificationDate";

        const int pconst_grdAllowanceAdjustment_ColIndex_Edit = 0;
        const int pconst_grdAllowanceAdjustment_ColIndex_Delete = 1;
        const int pconst_grdAllowanceAdjustment_ColIndex_EmployeeAdhocIncentiveID = 2;
        const int pconst_grdAllowanceAdjustment_ColIndex_IncentiveTypeID = 3;
        const int pconst_grdAllowanceAdjustment_ColIndex_EmployeeID = 4;
        const int pconst_grdAllowanceAdjustment_ColIndex_Code = 5;
        const int pconst_grdAllowanceAdjustment_ColIndex_Employee = 6;
        const int pconst_grdAllowanceAdjustment_ColIndex_Date = 7;
        const int pconst_grdAllowanceAdjustmentColIndex_Amount = 8;
        const int pconst_grdAllowanceAdjustment_ColIndex_Remark = 9;
        const int pconst_grdAllowanceAdjustment_ColIndex_IsVerified = 10;
        const int pconst_grdAllowanceAdjustment_ColIndex_CreatedBy = 11;
        const int pconst_grdAllowanceAdjustment_ColIndex_CreationDate = 12;
        const int pconst_grdAllowanceAdjustment_ColIndex_ModifyByID = 13;
        const int pconst_grdAllowanceAdjustment_ColIndex_ModificationDate = 14;


        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pg_HR_TAdhocIncentive"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pg_HR_TAdhocIncentive"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }


        private void Clear_Page_Control()
        {
            try
            {
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                ViewState["GeneralLedgerAccountGroupID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                BL_Common.Grid_Common_Function.Clear_Grid(grdAllowanceAdjustment);
                (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows.Clear();
                grdAllowanceAdjustment.DataSource = ViewState["HR_TAdhoc_Incentive"] as DataSet;
                ViewState["cmbReceivingMode_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                grdAllowanceAdjustment.DataBind();
                hdfSoftwareSubComponentID.Value = "";
                BL_Common.Grid_Common_Function.Clear_Grid(grdAllowanceAdjustment);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {

            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TAdhocIncentive, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_HR_TAdhocIncentive"] = SQL_MyScreenInitialInformation_DataSet;
                    //ViewState["Dates"] = "";
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ConfirmationPostBack_cmbAttendanceType"] = false;
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAllowanceAdjustment);
                    ViewState["HR_TAdhoc_Incentive"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdAllowanceAdjustment.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAllowanceAdjustment.DataBind();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    dtpFromDate.SelectedDate = new DateTime(objLogin_Information.ServerDate.Year, objLogin_Information.ServerDate.Month, 1);
                    dtpToDate.SelectedDate = objLogin_Information.ServerDate;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbParentIncentiveType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_SoftwareSubComponent.HR_TAdhocIncentive, 0, 0);
                    cmbParentIncentiveType.SelectedIndex = 1;
                    cmbParentIncentiveType_SelectedIndexChanged(null, null);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_HR = null;
                }
            }

        }

        protected void cmbParentIncentiveType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbIncentiveType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_SoftwareSubComponent.HR_TAdhocIncentive, Convert.ToInt32(cmbParentIncentiveType.SelectedValue), 1);

            if (cmbIncentiveType.Items.Count > 1)
            {
                cmbIncentiveType.Items.Insert(0, new RadComboBoxItem("All", "0"));
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
        }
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }


        protected void btnGetDetails_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (cmbParentIncentiveType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Parent Incentive Type.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbParentIncentiveType);
                    return;
                }
                if (dtpFromDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please provide From Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                    return;
                }
                if (dtpToDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please provide To Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                    return;
                }
                if (dtpToDate.SelectedDate < dtpFromDate.SelectedDate)
                {
                    ajxmngr.Alert("To Date cannot be less than From Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                    return;
                }

                if (dtpToDate.SelectedDate > objLogin_Information.ServerDate.Date)
                {
                    ajxmngr.Alert("To Date cannot be greater than server Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                    return;
                }


                DateTime varFromDate = Convert.ToDateTime(dtpFromDate.SelectedDate);
                DateTime varToDate = Convert.ToDateTime(dtpToDate.SelectedDate);

                objWS_HR = new WS_MetaCube.WS_HR();
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                ds = objWS_HR.Search_Adhoc_Incentive_GetDetail(
                     Convert.ToInt32(cmbParentIncentiveType.SelectedValue), Convert.ToInt32(cmbIncentiveType.SelectedValue),
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), 
                    varFromDate, varToDate,objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID,objLogin_Information.LoginOrganizationID);
                ViewState["HR_TAdhoc_Incentive"] = ds;
                grdAllowanceAdjustment.DataSource = ViewState["HR_TAdhoc_Incentive"];
                grdAllowanceAdjustment.DataBind();
                ViewState["Set_Edit_Delete_Column"] = true;
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record Found");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(bool varbtn)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAllowanceAdjustment, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            try
            {
                if (varbtn)
                {

                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0], pconst_grdAllowanceAdjustment_Code, pconst_grdAllowanceAdjustment_Delete, false) == false)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAllowanceAdjustment);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdAllowanceAdjustment, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0], pconst_grdAllowanceAdjustment_ColIndex_EmployeeAdhocIncentiveID, pconst_grdAllowanceAdjustment_ColIndex_Delete, false, pconst_grdAllowanceAdjustment_ColIndex_IncentiveTypeID, pconst_grdAllowanceAdjustment_ColIndex_EmployeeID, pconst_grdAllowanceAdjustment_ColIndex_Date) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAllowanceAdjustment);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }



                    for (int i = 0; i < (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows[i]["IsVerified"]) == true)
                        {
                            ajxmngr.Alert("This Incentive cannot be Edit as the the Varification is done.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAllowanceAdjustment);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }




                    //    DateTime varDate;
                    //    string[] varForMonth;
                    //    int varMounthNo = 0;
                    //    for (int i = 0; i < (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows.Count; i++)
                    //    {
                    //        varDate = Convert.ToDateTime((ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows[i]["Date"].ToString() == "" ? null : (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows[i]["Date"]);
                    //        varForMonth = Convert.ToString((ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows[i]["ForMonth"].ToString() == "" ? "" : (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows[i]["ForMonth"]).Split('-');

                    //        if (varForMonth[0].Trim() == "Jan")
                    //        {
                    //            varMounthNo = 1;
                    //        }
                    //        else if (varForMonth[0].Trim() == "Feb")
                    //        {
                    //            varMounthNo = 2;
                    //        }
                    //        else if (varForMonth[0].Trim() == "Mar")
                    //        {
                    //            varMounthNo = 3;
                    //        }
                    //        else if (varForMonth[0].Trim() == "Apr")
                    //        {
                    //            varMounthNo = 4;
                    //        }
                    //        else if (varForMonth[0].Trim() == "May")
                    //        {
                    //            varMounthNo = 5;
                    //        }
                    //        else if (varForMonth[0].Trim() == "Jun")
                    //        {
                    //            varMounthNo = 6;
                    //        }
                    //        else if (varForMonth[0].Trim() == "Jul")
                    //        {
                    //            varMounthNo = 7;
                    //        }
                    //        else if (varForMonth[0].Trim() == "Aug")
                    //        {
                    //            varMounthNo = 8;
                    //        }
                    //        else if (varForMonth[0].Trim() == "Sep")
                    //        {
                    //            varMounthNo = 9;
                    //        }
                    //        else if (varForMonth[0].Trim() == "Oct")
                    //        {
                    //            varMounthNo = 10;
                    //        }
                    //        else if (varForMonth[0].Trim() == "Nov")
                    //        {
                    //            varMounthNo = 11;
                    //        }
                    //        else if (varForMonth[0].Trim() == "Dec")
                    //        {
                    //            varMounthNo = 12;
                    //        }
                    //        DateTime first = new DateTime(Convert.ToInt32(varForMonth[1]), varMounthNo, 1);
                    //        DateTime last = first.AddMonths(1).AddSeconds(-1);


                    //        if (!(varDate >= first && varDate < last))
                    //        {
                    //            ajxmngr.Alert("Select Date Should be " + first.ToString("dd-MM-yyyy") + " and " + last.ToString("dd-MM-yyyy"));
                    //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAllowanceAdjustment, i, pconst_grdAllowanceAdjustment_Date, true);
                    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //}
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varID = 0;
                    WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                    objWS_HR = new WS_MetaCube.WS_HR();
                    DataSet Sql_MyDataSet = new DataSet();
                    try
                    {
                        varID = objWS_HR.Save_Adhoc_Incentive((ViewState["HR_TAdhoc_Incentive"] as DataSet), objLogin_Information.LoginUserID);
                        if (varID == 0)
                        {
                            btnGetDetails_Click(null, null);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                            ajxmngr.Alert("Record saved successfully !");
                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                    //$$$ If Screen is in edit mode then update record
                }
            }
        }
        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {

            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);

        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow, 0);
            if (cmbAttendanceType.SelectedValue == "1")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, objLogin_Information.LoginOrganizationUnitID
               , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                  (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, objLogin_Information.LoginOrganizationUnitID
                  , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                  );
            }
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            hdfIsNightShift.Value = My_DataRow["IsNightShift"].ToString();
            if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
            {
                btnGetDetails_Click(null, null);
            }
            else
            {
                (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows.Clear();
                grdAllowanceAdjustment.DataSource = ViewState["HR_TAdhoc_Incentive"] as DataSet;
                grdAllowanceAdjustment.DataBind();
            }
            ViewState["ImageButtonClicked"] = false;
        }


        protected void grdAllowanceAdjustment_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAllowanceAdjustment_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Code].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Code].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAllowanceAdjustment.Columns[pconst_grdAllowanceAdjustment_ColIndex_Code].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Code].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAllowanceAdjustment_Code.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAllowanceAdjustment.ID);

                //   ((e.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_ForMonth].Controls[0] as RadComboBox).AutoPostBack = true;
                //   ((e.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_ForMonth].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbForMonth_SelectedIndexChanged);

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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TAdhoc_Incentive"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdAllowanceAdjustment.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdAllowanceAdjustment.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);
                    if (DataSet_Row[pconst_grdAllowanceAdjustment_EmployeeAdhocIncentiveID].ToString() == "0")
                    {
                        DataSet_Row[pconst_grdAllowanceAdjustment_IsVerified] = "False";
                    }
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
                                if (e.Item.OwnerGridID == grdAllowanceAdjustment.ID)
                                {
                                    DataSet_Row[pconst_grdAllowanceAdjustment_Delete] = false;

                                    if (BL_Common.Form_Common_Method.Check_AdjustmentEmployeeCode(Convert.ToInt32(DataSet_Row.ItemArray[pconst_grdAllowanceAdjustment_ColIndex_EmployeeID]), Convert.ToDateTime(DataSet_Row.ItemArray[pconst_grdAllowanceAdjustment_ColIndex_Date]), 3))
                                    {
                                        e.Canceled = true;
                                        ajxmngr.Alert("Record Already Exist For Selected Employee & Date, kindly Search The Record");
                                        ViewState["HR_TAdhoc_Incentive"] = SQL_MyDataSet_Detail_Information;
                                        return;


                                    }
                                    else
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);


                                    }


                                }

                                ViewState["HR_TAdhoc_Incentive"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdAllowanceAdjustment.ID)
                                {
                                    DataSet_Row[pconst_grdAllowanceAdjustment_Edit] = true;
                                }
                                ViewState["HR_TAdhoc_Incentive"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAllowanceAdjustment.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TAdhoc_Incentive"];
                    if (e.Item.OwnerGridID == grdAllowanceAdjustment.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAllowanceAdjustment_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAllowanceAdjustment_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAllowanceAdjustment_Delete].ToString()));
                        ViewState["HR_TAdhoc_Incentive"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch
            {
                e.Canceled = true;
                //lblMessage.Text = ex.Message;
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
                if (varColumnUniqueName == pconst_grdAllowanceAdjustment_IncentiveTypeID)
                {
                    ajxmngr.Alert("Please Select Allowance  Type.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAllowanceAdjustment, varItemIndex, pconst_grdAllowanceAdjustment_IncentiveTypeID, false);
                }

                if (varColumnUniqueName == pconst_grdAllowanceAdjustment_EmployeeID)
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAllowanceAdjustment, varItemIndex, pconst_grdAllowanceAdjustment_EmployeeID, false);
                }

                if (varColumnUniqueName == pconst_grdAllowanceAdjustment_Date)
                {
                    ajxmngr.Alert("Please Select Date.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAllowanceAdjustment, varItemIndex, pconst_grdAllowanceAdjustment_Date, false);
                }

                if (varColumnUniqueName == pconst_grdAllowanceAdjustment_IncentiveAmount)
                {
                    ajxmngr.Alert("Please Provide Incentive Amount.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAllowanceAdjustment, varItemIndex, pconst_grdAllowanceAdjustment_IncentiveAmount, false);
                }

                if (varColumnUniqueName == pconst_grdAllowanceAdjustment_Remark)
                {
                    ajxmngr.Alert("Please Provide Remark.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAllowanceAdjustment, varItemIndex, pconst_grdAllowanceAdjustment_Remark, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }
        protected void grdAllowanceAdjustment_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAllowanceAdjustment.DataSource = (ViewState["HR_TAdhoc_Incentive"] as DataSet);
            }
        }
        protected void grdAllowanceAdjustment_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAllowanceAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdAllowanceAdjustment);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdAllowanceAdjustment_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAllowanceAdjustment_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAllowanceAdjustment_IsVerified].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAllowanceAdjustment_IsVerified].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAllowanceAdjustment_Date].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy";
                (item[pconst_grdAllowanceAdjustment_Date].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy";

                (item[pconst_grdAllowanceAdjustment_IncentiveTypeID].Controls[0] as RadComboBox).DropDownWidth = 200;


                //if ((item[pconst_grdAllowanceAdjustment_AllowanceAdjustmentID].Controls[0] as RadNumericTextBox).Text != null && (item[pconst_grdAllowanceAdjustment_AllowanceAdjustmentID].Controls[0] as RadNumericTextBox).Text != "0" && (item[pconst_grdAllowanceAdjustment_AllowanceAdjustmentID].Controls[0] as RadNumericTextBox).Text != "")                                    
                //{
                //    ((e.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_ForMonth].Controls[0] as RadComboBox).Enabled = false;
                //    ((e.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Code].Controls[0] as TextBox).Enabled = false;
                //    ((e.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Date].Controls[0] as RadDatePicker).Enabled = false;
                //}
                if ((item[pconst_grdAllowanceAdjustment_Date].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (item[pconst_grdAllowanceAdjustment_Date].Controls[0] as RadDatePicker).SelectedDate = System.DateTime.Now.Date;
                }

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAllowanceAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdAllowanceAdjustment_Code].Controls[0] as TextBox), (item[pconst_grdAllowanceAdjustment_Remark].Controls[0] as TextBox));
                //   BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAllowanceAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdAllowanceAdjustment_Code].Controls[0] as DropDownList), (item[pconst_grdAllowanceAdjustment_AllowanceType].Controls[0] as DropDownList));
                // BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAllowanceAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdAllowanceAdjustment_Code].Controls[0] as DropDownList), (item[pconst_grdAllowanceAdjustment_AdjustmentType].Controls[0] as DropDownList));
            }
        }
        protected void grdAllowanceAdjustment_ItemCommand(object source, GridCommandEventArgs e)
        {
            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
            {
                if ((grdAllowanceAdjustment.Items[e.Item.ItemIndex][pconst_grdAllowanceAdjustment_EmployeeAdhocIncentiveID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdAllowanceAdjustment.Items[e.Item.ItemIndex][pconst_grdAllowanceAdjustment_EmployeeAdhocIncentiveID].Text != pconst_grdBlankSpace)
                     && (Convert.ToBoolean(grdAllowanceAdjustment.Items[e.Item.ItemIndex][pconst_grdAllowanceAdjustment_IsVerified].Text) == true)
                     && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Edit/Delete Not Allowed.");
                    return;
                }
            }




            hdfSearchComponent.Value = "";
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

                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        grdAllowanceAdjustment.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TAdhoc_Incentive"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {



                    if ((grdAllowanceAdjustment.EditItems.Count != 0) || (grdAllowanceAdjustment.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdAllowanceAdjustment.Rebind();
                    }
                }
            }
        }

        protected void grdAllowanceAdjustment_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAllowanceAdjustment.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAllowanceAdjustment, (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0], pconst_grdAllowanceAdjustment_Edit, pconst_grdAllowanceAdjustment_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;

            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                        {
                            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_cmbAttendanceType"]) == true)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbAttendanceType.ID, false);
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows.Clear();
                                    BL_Common.Grid_Common_Function.Clear_Grid(grdAllowanceAdjustment);
                                    grdAllowanceAdjustment.Rebind();
                                    GridColumnChange();
                                }
                                else
                                {
                                    cmbAttendanceType.SelectedValue = ViewState["cmbReceivingMode_Old"].ToString();
                                }
                                ViewState["ConfirmationPostBack_cmbAttendanceType"] = false;
                            }
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows.Clear();
                                    grdAllowanceAdjustment.Rebind();
                                    txtEmployee_TextChanged(sender, e);
                                }
                                else
                                {
                                    txtEmployee.Text = ViewState["Code"].ToString();

                                }
                                ViewState["ConfirmationPostBack_Customer"] = false;
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtEmployee.ID.ToString(), false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAllowanceAdjustment.ID.ToString(), false);
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TAdhocIncentive);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtEmployee.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployee);
                                                varControlArrayList.Add(txtEmployeeDescription);
                                                varControlArrayList.Add(hdfIsNightShift);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
                                                {
                                                    btnGetDetails_Click(null, null);
                                                }
                                                else
                                                {
                                                    (ViewState["HR_TAdhoc_Incentive"] as DataSet).Tables[0].Rows.Clear();
                                                    grdAllowanceAdjustment.DataSource = ViewState["HR_TAdhoc_Incentive"] as DataSet;
                                                    grdAllowanceAdjustment.DataBind();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                            }
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAllowanceAdjustment.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAllowanceAdjustment_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAllowanceAdjustment_Code)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Code].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Employee].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        Session["grdAllowanceAdjustment_Row"] = null;

                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Date].Controls[0] as RadDatePicker));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Code].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Employee].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdAllowanceAdjustment_Row"] = null;
                                                }

                                            }
                                        }
                                        break;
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAllowanceAdjustment_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdAllowanceAdjustment_Row"];
            }
        }

        protected void cmbAttendanceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdAllowanceAdjustment.Items.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_cmbAttendanceType"] = true;
                return;
            }

            if (cmbAttendanceType.SelectedValue == "1")
            {
                btnSave.Visible = true;
                btnClear.Visible = true;
            }
            else if (cmbAttendanceType.SelectedValue == "2")
            {
                btnSave.Visible = true;
                btnClear.Visible = true;
            }
            txtEmployee.Text = "";
            txtEmployeeDescription.Text = "";
            hdfEmployeeID.Value = "";
            GridColumnChange();
            lblMessage.Text = "";
            ViewState["ConfirmationPostBack_cmbAttendanceType"] = true;
        }

        protected void dsIncentiveType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsIncentiveType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_TAdhocIncentive, objLogin_Information.LoginRoleID, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify), 5, 1);//5 for adhoc
        }



        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            if (cmbAttendanceType.SelectedValue == "1")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAllowanceAdjustment_Code.ToString()), out My_DataRow,
                 (byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, objLogin_Information.LoginOrganizationUnitID
                 , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAllowanceAdjustment_Code.ToString()), out My_DataRow,
                     (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                   );
            }

            (varGridEditableItem[pconst_grdAllowanceAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAllowanceAdjustment_Code].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAllowanceAdjustment_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdAllowanceAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAllowanceAdjustment_Code].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAllowanceAdjustment_Date].Controls[0] as RadDatePicker));

            }
        }


        private void GridColumnChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);



            if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 1)
            {
                //grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_HRs).Visible = true;
                //(grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_HRs) as GridBoundColumn).ReadOnly = false;

                //grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_HRs_Comp).Visible = true;
                //(grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_HRs_Comp) as GridBoundColumn).ReadOnly = false;

                //grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_Mins).Visible = true;
                //(grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_Mins) as GridBoundColumn).ReadOnly = false;

                //grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_Day).Visible = false;
                //(grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_Day) as GridBoundColumn).ReadOnly = true;
            }
            else if (Convert.ToByte(cmbAttendanceType.SelectedValue) == 2)
            {
                //grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_Day).Visible = true;
                //(grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_Day) as GridBoundColumn).ReadOnly = false;

                //grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_Day_Comp).Visible = true;
                //(grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_Day_Comp) as GridBoundColumn).ReadOnly = false;

                //grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_HRs).Visible = false;
                //(grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_HRs) as GridBoundColumn).ReadOnly = true;

                //grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_Mins).Visible = false;
                //(grdAllowanceAdjustment.MasterTableView.GetColumn(pconst_grdAllowanceAdjustment_Mins) as GridBoundColumn).ReadOnly = true;
            }
            grdAllowanceAdjustment.Rebind();
        }
        protected void btnSearchComponent_Click1(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAllowanceAdjustment_Row"];
            ViewState["ImageButtonClicked"] = true;

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAllowanceAdjustment_Code].Controls[0] as TextBox), e);
                }
            }
        }
        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void cmbForMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem item = (sender as RadComboBox).NamingContainer as GridEditableItem;
            (item[pconst_grdAllowanceAdjustment_Date].Controls[0] as RadDatePicker).SelectedDate = null;
        }


    }
}
