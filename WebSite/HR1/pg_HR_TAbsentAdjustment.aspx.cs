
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


namespace DentaSoft.HR1
{
    public partial class pg_HR_TAbsentAdjustment : System.Web.UI.Page
    {

        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdBlankSpace = "&nbsp;";
        const string pconst_grdAbsentAdjustment_Edit = "Edit";
        const string pconst_grdAbsentAdjustment_Delete = "Delete";
        const string pconst_grdAbsentAdjustment_AbsentAdjustmentID = "AbsentAdjustmentID";
        const string pconst_grdAbsentAdjustment_EmployeeID = "EmployeeID#";
        const string pconst_grdAbsentAdjustment_Code = "Code";
        const string pconst_grdAbsentAdjustment_Employee = "Employee";
        const string pconst_grdAbsentAdjustment_AbsentAdjustmentTypeID = "AbsentAdjustmentTypeID#";
        const string pconst_grdAbsentAdjustment_AbsentAdjustmentDate = "AbsentAdjustmentDate#";
        const string pconst_grdAbsentAdjustment_Remark = "Remark";
        const string pconst_grdAbsentAdjustment_CreatedBy = "CreatedBy";
        const string pconst_grdAbsentAdjustment_CreationDate = "CreationDate";
        const string pconst_grdAbsentAdjustment_ModifyByID = "ModifyBy";
        const string pconst_grdAbsentAdjustment_ModificationDate = "ModificationDate";
        

        const int pconst_grdAbsentAdjustment_ColIndex_Edit = 0;
        const int pconst_grdAbsentAdjustment_ColIndex_Delete = 1;
        const int pconst_grdAbsentAdjustment_ColIndex_AbsentAdjustmentID = 2;
        const int pconst_grdAbsentAdjustment_ColIndex_EmployeeID = 3;
        const int pconst_grdAbsentAdjustment_ColIndex_Code = 4;
        const int pconst_grdAbsentAdjustment_ColIndex_Employee = 5;
        const int pconst_grdAbsentAdjustment_ColIndex_AbsentAdjustmentTypeID = 6;
        const int pconst_grdAbsentAdjustment_ColIndex_AbsentAdjustmentDate = 7;
        const int pconst_grdAbsentAdjustment_ColIndex_Remark = 8;
        const int pconst_grdAbsentAdjustment_ColIndex_CreatedBy = 9;
        const int pconst_grdAbsentAdjustment_ColIndex_CreationDate = 10;
        const int pconst_grdAbsentAdjustment_ColIndex_ModifyByID = 11;
        const int pconst_grdAbsentAdjustment_ColIndex_ModificationDate = 12;
        const int pconst_grdAbsentAdjustment_ColIndex_IsProcessed = 13;
        


        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pg_HR_TAbsentAdjustment"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pg_HR_TAbsentAdjustment"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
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
                dtpDate.SelectedDate = null;
                ViewState["GeneralLedgerAccountGroupID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                BL_Common.Grid_Common_Function.Clear_Grid(grdAbsentAdjustment);
                (ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet).Tables[0].Rows.Clear();
                grdAbsentAdjustment.DataSource = ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet;
                ViewState["cmbReceivingMode_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                grdAbsentAdjustment.DataBind();
                hdfSoftwareSubComponentID.Value = "";
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TAbsentAdjustment)] = null;
                BL_Common.Grid_Common_Function.Clear_Grid(grdAbsentAdjustment);
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Set_Default_Value_In_Controls();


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
        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TAbsentAdjustment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_HR_TAbsentAdjustment"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ConfirmationPostBack_cmbAttendanceType"] = false;
                    dtpDate.SelectedDate = System.DateTime.Now;
                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAbsentAdjustment);
                    ViewState["HR_TAbsentAdjustment_Adjs"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdAbsentAdjustment.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAbsentAdjustment.DataBind();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    cmbAttendanceType.SelectedValue = "1";
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    cmbYear.SelectedValue = System.DateTime.Now.Year.ToString();
                    cmbAttendanceType_SelectedIndexChanged(null, null);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }


        protected void btnGetDetails_Click(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet ds = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                ds = objWS_HR.Search_Absent_Adjus(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    (cmbMonth.Text == "" ? "" : cmbMonth.Text),
                    Convert.ToInt32(cmbYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbYear.SelectedValue),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToDateTime(dtpDate.SelectedDate == null ? objLogin_Information.NullDate : dtpDate.SelectedDate),
                    Convert.ToInt32(cmbAttendanceType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAttendanceType.SelectedValue)
                    , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
                ViewState["HR_TAbsentAdjustment_Adjs"] = ds;
                grdAbsentAdjustment.DataSource = ViewState["HR_TAbsentAdjustment_Adjs"];
                grdAbsentAdjustment.DataBind();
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

            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TAbsentAdjustment_Adjs"];


            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAbsentAdjustment, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            try
            {
                if (varbtn)
                {

                    //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet).Tables[0], pconst_grdAbsentAdjustment_Code, pconst_grdAbsentAdjustment_Delete, false) == false)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAbsentAdjustment);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if(SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record Found");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {

                        if (BL_Common.Form_Common_Method.fn_Check_AbsentEmployee(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAbsentAdjustment_ColIndex_EmployeeID]), Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAbsentAdjustment_ColIndex_AbsentAdjustmentDate])) == false)
                        {
                           
                            ajxmngr.Alert("Provided Employe Code:" + Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAbsentAdjustment_Code]) 
                                +" is not absent for provided date:" + Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAbsentAdjustment_AbsentAdjustmentDate.Remove(pconst_grdAbsentAdjustment_AbsentAdjustmentDate.Length - 1)]).ToString("dd-MM-yyyy"));
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAbsentAdjustment, i, pconst_grdAbsentAdjustment_Code, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                           
                        }
                    }


                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdAbsentAdjustment, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet).Tables[0], pconst_grdAbsentAdjustment_ColIndex_AbsentAdjustmentID, pconst_grdAbsentAdjustment_ColIndex_Delete, false, pconst_grdAbsentAdjustment_ColIndex_EmployeeID, pconst_grdAbsentAdjustment_ColIndex_AbsentAdjustmentDate) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAbsentAdjustment);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                  
                }
                else
                {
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
                        varID = objWS_HR.Save_AbsentAdjustment_Information(Session, (ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet), objLogin_Information.LoginUserID);
                        if (varID == 0)
                        {
                            btnClear_Click(null, null);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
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
            if (cmbAttendanceType.SelectedValue == "1")
            {
               // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
               //(byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, objLogin_Information.LoginOrganizationUnitID
               //);

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID
               );
            }
            else
            {
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                //  (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, objLogin_Information.LoginOrganizationUnitID
                //  );
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                  (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID
                  );
            }
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
           
            if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
            {
                btnGetDetails_Click(null, null);
            }
            else
            {
                (ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet).Tables[0].Rows.Clear();
                grdAbsentAdjustment.DataSource = ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet;
                grdAbsentAdjustment.DataBind();
            }
            ViewState["ImageButtonClicked"] = false;
        }

      
        protected void dsAbsentAdjustmentTypeID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsAbsentAdjustmentTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TAbsentAdjustmentType);
        }

        protected void grdAbsentAdjustment_ItemCreated(object sender, GridItemEventArgs e)
        {

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAbsentAdjustment_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdAbsentAdjustment_Code].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAbsentAdjustment_Code].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmployeeCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAbsentAdjustment.Columns[pconst_grdAbsentAdjustment_ColIndex_Code].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdAbsentAdjustment_Code].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAbsentAdjustment_Code.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAbsentAdjustment.ID);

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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TAbsentAdjustment_Adjs"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdAbsentAdjustment.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdAbsentAdjustment.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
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
                                if (e.Item.OwnerGridID == grdAbsentAdjustment.ID)
                                {
                                    DataSet_Row[pconst_grdAbsentAdjustment_Delete] = false;


                                    if (BL_Common.Form_Common_Method.Check_AdjustmentEmployeeCode(Convert.ToInt32(DataSet_Row.ItemArray[pconst_grdAbsentAdjustment_ColIndex_EmployeeID]), Convert.ToDateTime(DataSet_Row.ItemArray[pconst_grdAbsentAdjustment_ColIndex_AbsentAdjustmentDate]), 2))
                                    {
                                        e.Canceled = true;
                                        ajxmngr.Alert("Record Already Exist For Selected Employee & Date, kindly Search The Record");
                                        ViewState["HR_TAbsentAdjustment_Adjs"] = SQL_MyDataSet_Detail_Information;
                                        return;
                                    }
                                    else if (BL_Common.Form_Common_Method.fn_Check_AbsentEmployee(Convert.ToInt32(DataSet_Row.ItemArray[pconst_grdAbsentAdjustment_ColIndex_EmployeeID]), Convert.ToDateTime(DataSet_Row.ItemArray[pconst_grdAbsentAdjustment_ColIndex_AbsentAdjustmentDate])) == false)
                                    {
                                        e.Canceled = true;
                                        ajxmngr.Alert("Provided Employe Code: " +  Convert.ToString(DataSet_Row.ItemArray[pconst_grdAbsentAdjustment_ColIndex_Code]) + " is not absent for provided Date:" + Convert.ToDateTime(DataSet_Row.ItemArray[pconst_grdAbsentAdjustment_ColIndex_AbsentAdjustmentDate]).ToString("dd-MM-yyyy"));
                                        ViewState["HR_TAbsentAdjustment_Adjs"] = SQL_MyDataSet_Detail_Information;
                                        return;

                                    }
                                    else
                                    {
                                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                    }
                                   
                                }

                                ViewState["HR_TAbsentAdjustment_Adjs"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdAbsentAdjustment.ID)
                                {
                                    DataSet_Row[pconst_grdAbsentAdjustment_Edit] = true;
                                }
                                ViewState["HR_TAbsentAdjustment_Adjs"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAbsentAdjustment.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TAbsentAdjustment_Adjs"];
                    if (e.Item.OwnerGridID == grdAbsentAdjustment.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAbsentAdjustment_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAbsentAdjustment_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAbsentAdjustment_Delete].ToString()));
                        ViewState["HR_TAbsentAdjustment_Adjs"] = SQL_MyDataSet_Detail_Information;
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
                if (varColumnUniqueName == pconst_grdAbsentAdjustment_EmployeeID)
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAbsentAdjustment, varItemIndex, pconst_grdAbsentAdjustment_EmployeeID, false);
                }

                if (varColumnUniqueName == pconst_grdAbsentAdjustment_AbsentAdjustmentDate)
                {
                    ajxmngr.Alert("Please select Absent Adjustment Date.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAbsentAdjustment, varItemIndex, pconst_grdAbsentAdjustment_AbsentAdjustmentDate, false);
                }
                if (varColumnUniqueName == pconst_grdAbsentAdjustment_AbsentAdjustmentTypeID)
                {
                    ajxmngr.Alert("Please Select Absent Adjustment Type.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAbsentAdjustment, varItemIndex, pconst_grdAbsentAdjustment_AbsentAdjustmentTypeID, false);
                }
              
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }
        protected void grdAbsentAdjustment_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAbsentAdjustment.DataSource = (ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet);
            }
        }
        protected void grdAbsentAdjustment_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAbsentAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdAbsentAdjustment);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdAbsentAdjustment_Employee].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAbsentAdjustment_Employee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAbsentAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdAbsentAdjustment_Code].Controls[0] as TextBox), (item[pconst_grdAbsentAdjustment_Remark].Controls[0] as TextBox));
            }
        }
        protected void grdAbsentAdjustment_ItemCommand(object source, GridCommandEventArgs e)
        {            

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
                        grdAbsentAdjustment.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_TAbsentAdjustment_Adjs"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdAbsentAdjustment.EditItems.Count != 0) || (grdAbsentAdjustment.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdAbsentAdjustment.Rebind();
                    }
                }
            }
        }

        protected void grdAbsentAdjustment_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAbsentAdjustment.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAbsentAdjustment, (ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet).Tables[0], pconst_grdAbsentAdjustment_Edit, pconst_grdAbsentAdjustment_Delete, i);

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
                                    (ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet).Tables[0].Rows.Clear();
                                    BL_Common.Grid_Common_Function.Clear_Grid(grdAbsentAdjustment);
                                    grdAbsentAdjustment.Rebind();
                                   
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
                                    (ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet).Tables[0].Rows.Clear();
                                    grdAbsentAdjustment.Rebind();
                                    txtEmployee_TextChanged(sender, e);
                                }
                                else
                                {
                                    txtEmployee.Text = ViewState["Code"].ToString();

                                }
                                ViewState["ConfirmationPostBack_Customer"] = false;
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtEmployee.ID.ToString(), false);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdAbsentAdjustment.ID.ToString(), false);
                            }
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TAbsentAdjustment);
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
                                               

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
                                                {
                                                    btnGetDetails_Click(null, null);
                                                }
                                                else
                                                {
                                                    (ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet).Tables[0].Rows.Clear();
                                                    grdAbsentAdjustment.DataSource = ViewState["HR_TAbsentAdjustment_Adjs"] as DataSet;
                                                    grdAbsentAdjustment.DataBind();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                            }
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAbsentAdjustment.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAbsentAdjustment_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAbsentAdjustment_Code)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAbsentAdjustment_EmployeeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAbsentAdjustment_Code].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAbsentAdjustment_Employee].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                        Session["grdAbsentAdjustment_Row"] = null;

                                                        hdfSearchComponent.Value = "";
                                                        if (((e1.Item as GridEditableItem)[pconst_grdAbsentAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAbsentAdjustment_AbsentAdjustmentTypeID].Controls[0] as RadNumericTextBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAbsentAdjustment_Code].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAbsentAdjustment_Employee].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["grdAbsentAdjustment_Row"] = null;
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

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAbsentAdjustment_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdAbsentAdjustment_Row"];
            }
        }

        protected void cmbAttendanceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (grdAbsentAdjustment.Items.Count > 0)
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
            lblMessage.Text = "";
            ViewState["ConfirmationPostBack_cmbAttendanceType"] = true;
        }

        

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            if (cmbAttendanceType.SelectedValue == "1")
            {
               // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAbsentAdjustment_Code.ToString()), out My_DataRow,
               //  (byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, objLogin_Information.LoginOrganizationUnitID
               //);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAbsentAdjustment_Code.ToString()), out My_DataRow,
                 (byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID
               );
            }
            else
            {
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAbsentAdjustment_Code.ToString()), out My_DataRow,
                //     (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, objLogin_Information.LoginOrganizationUnitID
                //   );
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAbsentAdjustment_Code.ToString()), out My_DataRow,
                     (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                   );
            }

            (varGridEditableItem[pconst_grdAbsentAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAbsentAdjustment_Code].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAbsentAdjustment_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdAbsentAdjustment_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAbsentAdjustment_Code].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAbsentAdjustment_AbsentAdjustmentTypeID].Controls[0] as RadComboBox));
            }
        }


      
        protected void btnSearchComponent_Click1(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAbsentAdjustment_Row"];
            ViewState["ImageButtonClicked"] = true;

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    txtEmployeeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAbsentAdjustment_Code].Controls[0] as TextBox), e);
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

       
    }
}
    


