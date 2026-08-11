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

namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployeeRejoin : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_HR With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        WS_MetaCube.WS_HR objWS_HR;


        const byte pconstDataSet_Table_hr_MEmployeeRejoin = 0;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdEmployeeInformation_Edit = "Edit";
        const string pconst_grdEmployeeInformation_Delete = "Delete";
        const string pconst_grdEmployeeInformation_EmployeeDesignationMappingID = "EmployeeDesignationMappingID";

        const string pconst_grdEmployeeInformation_EmployeeID = "EmployeeID#";
        const string pconst_grdEmployeeInformation_EmployeeCode = "EmployeeCode@";
        const string pconst_grdEmployeeInformation_Employee = "Employee$";
        const string pconst_grdEmployeeInformation_EmployeeDesignationID = "EmployeeDesignationID#";
        const string pconst_grdEmployeeInformation_EmployeeDesignationCode = "DesignationCode@";
        const string pconst_grdEmployeeInformation_EmployeeDesignation = "Designation$";
        const string pconst_grdEmployeeInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdEmployeeInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdEmployeeInformation_NewEffectiveFrom = "NewEffectiveFrom";

        const string pconst_grdEmployeeInformation_Createdby = "Createdby";
        const string pconst_grdEmployeeInformation_CreationDate = "CreationDate";
        const string pconst_grdEmployeeInformation_Modificationby = "Modificationby";
        const string pconst_grdEmployeeInformation_ModificationDate = "ModificationDate";

        const string pconst_grdEmployeeInformation_EmployeeID1 = "EmployeeID";
        const string pconst_grdEmployeeInformation_EmployeeCode1 = "EmployeeCode";
        const string pconst_grdEmployeeInformation_Employee1 = "Employee";
        const string pconst_grdEmployeeInformation_EmployeeDesignationID1 = "EmployeeDesignationID";
        const string pconst_grdEmployeeInformation_EmployeeDesignationCode1 = "DesignationCode";
        const string pconst_grdEmployeeInformation_EmployeeDesignation1 = "Designation";
        const string pconst_grdEmployeeInformation_NewEffectiveFrom1 = "NewEffectiveFrom";
        const string pconst_grdEmployeeInformation_Remarks = "Remarks";


        const int pconst_grdEmployeeInformation_ColIndex_Edit = 0;
        const int pconst_grdEmployeeInformation_ColIndex_Delete = 1;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeDesignationMappingID = 2;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeID = 3;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeCode = 4;
        const int pconst_grdEmployeeInformation_ColIndex_Employee = 5;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeDesignationID = 6;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeDesignationCode = 7;
        const int pconst_grdEmployeeInformation_ColIndex_EmployeeDesignation = 8;
        const int pconst_grdEmployeeInformation_ColIndex_EffectiveFrom = 9;
        const int pconst_grdEmployeeInformation_ColIndex_EffectiveTo = 10;
        const int pconst_grdEmployeeInformation_ColIndex_NewEffectiveFrom = 11;
        const int pconst_grdEmployeeInformation_ColIndex_Createdby = 12;
        const int pconst_grdEmployeeInformation_ColIndex_CreationDate = 13;
        const int pconst_grdEmployeeInformation_ColIndex_Modificationby = 14;
        const int pconst_grdEmployeeInformation_ColIndex_ModificationDate = 15;

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_MEmployeeRejoin"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {

            }
            catch (Exception)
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["hr_MEmployeeRejoin_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["hr_MEmployeeRejoin_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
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
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    SQL_MyDataSet_Detail_Information = objWS_HR.EmployeeRejoin_Search_Detail_Information(Convert.ToInt32(ViewState["EmployeeID"].ToString() == "" ? "0" : ViewState["EmployeeID"]));
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 0)
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            ViewState["EmployeeRejoinID"] = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeRejoinID"].ToString();
                            hdfEmployeeID.Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OldEmployeeID"].ToString();
                            txtEmployeeCode.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"].ToString();
                            txtEmployee.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Employee"].ToString();
                            txtReason.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Reason"].ToString();
                        }

                        ViewState["hr_MEmployeeRejoin"] = SQL_MyDataSet_Detail_Information;
                        Session["hr_MEmployeeRejoin_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else
                    {
                        ViewState["hr_MEmployeeRejoin"] = SQL_MyDataSet_Detail_Information;
                        Session["hr_MEmployeeRejoin_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        ajxmngr.Alert("No Record Found.");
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

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                }
            }
            catch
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
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeCode.Text = "";
                lblMessage.Text = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                Set_Grid_Value_From_DataSet(false, true);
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
            int varEmployeeID = Convert.ToInt32(ViewState["EmployeeID"].ToString() == "" ? "0" : ViewState["EmployeeID"]);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                (byte)BL_Common.Common.Enum_SituationID.Eight, varEmployeeID, 0, 0
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );

            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReason);
            }
            else
            {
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
                    ViewState["EmployeeRejoinID"] = 0;
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeRejoin, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["hr_MEmployeeRejoin_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfCurEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtCurEmployeeCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtCurEmployee.Text = Server.UrlDecode(Request.QueryString["Description"]);
                        Set_Grid_Value_From_DataSet(true, true);
                    }
                    else
                    {
                        Set_Grid_Value_From_DataSet(true, true);
                    }
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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

                //string varUOMGroupCode;
                int varError_Number = 0;

                try
                {
                    int varEmployeeRejoinID = Convert.ToInt32(ViewState["EmployeeRejoinID"].ToString() == "" ? "0" : ViewState["EmployeeRejoinID"]);
                    int varEmployeeID = Convert.ToInt32(ViewState["EmployeeID"].ToString() == "" ? "0" : ViewState["EmployeeID"]);
                    int varOldEmployeeID = Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value);
                    string Reason = txtReason.Text == "" ? "0" : txtReason.Text;
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_HR.hr_MEmployeeRejoin_Save_Detail_Information(varEmployeeRejoinID, varEmployeeID, varOldEmployeeID, Reason);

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
            Set_Grid_Value_From_DataSet(false, false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
        }

        private void Set_Employee_Row(GridEditableItem varGridEditableItem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32((varGridEditableItem[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                DataSet SQL_MyDataSet_For_Employee = new DataSet();
                objWS_HR = new WS_MetaCube.WS_HR();

                SQL_MyDataSet_For_Employee = objWS_HR.EmployeeDesignationMapping_Search_Detail_Information(
                    Convert.ToInt32((varGridEditableItem[pconst_grdEmployeeInformation_EmployeeID].Controls[0] as RadNumericTextBox).Text));

                if (SQL_MyDataSet_For_Employee.Tables[0].Rows.Count == 1)
                {
                    (varGridEditableItem[pconst_grdEmployeeInformation_EffectiveFrom].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0]["EffectiveFrom"]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0]["EffectiveFrom"]).ToString());
                    (varGridEditableItem[pconst_grdEmployeeInformation_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0]["EffectiveTo"]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0]["EffectiveTo"]).ToString());
                    //(varGridEditableItem[pconst_grdEmployeeInformation_NewEffectiveFrom].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime((SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_NewEffectiveFrom1]).ToString() == "" ? null : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_NewEffectiveFrom1]).ToString());
                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeDesignationID].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_EmployeeDesignationID1].ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeDesignationCode].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_EmployeeDesignationCode1].ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_EmployeeDesignation].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_EmployeeDesignation1].ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_Createdby].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_Createdby].ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_CreationDate].Controls[0] as TextBox).Text = (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_CreationDate]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_CreationDate]).ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_Modificationby].Controls[0] as TextBox).Text = SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_Modificationby].ToString();
                    (varGridEditableItem[pconst_grdEmployeeInformation_ModificationDate].Controls[0] as TextBox).Text = (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_ModificationDate]).ToString() == "" ? Convert.ToString(objLogin_Information.NullDate) : (SQL_MyDataSet_For_Employee.Tables[0].Rows[0][pconst_grdEmployeeInformation_ModificationDate]).ToString();
                }
                else
                {
                    (varGridEditableItem[pconst_grdEmployeeInformation_EffectiveFrom].Controls[0] as RadDatePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdEmployeeInformation_EffectiveTo].Controls[0] as RadDatePicker).SelectedDate = null;
                    (varGridEditableItem[pconst_grdEmployeeInformation_NewEffectiveFrom].Controls[0] as RadDatePicker).SelectedDate = null;
                }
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeRejoin);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployee);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReason);
                                                }
                                                else
                                                {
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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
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


    }
}
