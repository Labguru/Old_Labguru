using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;


namespace DentaSoft.HR1
{
    public partial class pg_Hr_TEmployeeMonthlyShortFallHrsOrDayAdjustment : System.Web.UI.Page
    {
        #region Varibles_Declaration

        //*** Changes required if module is different
        const byte pconstDataSet_Table_EmployeeShortFallAdjustment = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;


        const string pconst_grdEmployeeShortFallAdjustment_Select = "Select";
        const string pconst_grdEmployeeShortFallAdjustment_Edit = "Edit";
        const string pconst_grdEmployeeShortFallAdjustment_Delete = "Delete";

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["EmployeeShortFallAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["EmployeeShortFallAdjustment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varGetValidationMsg = "";
            try
            {
                // BL_Common.Grid_Common_Function.Clear_Grid(grdEmployeeShortFallAdjustment);
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdEmployeeShortFallAdjustment);
                    Session["EmployeeShortFallAdjustment_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["EmployeeShortFallAdjustment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    lblRecordCount.Text = "";
                    
                }
                else
                {

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Search_Detail_Information_HR_TEmployeeShortFallAdjustment(
                         Convert.ToInt32(cmbAdjustmentType.SelectedValue),
                         Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                         Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value),
                         Convert.ToInt32(cmbYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbYear.SelectedValue),
                         Convert.ToString(cmbMonth.Text == "" ? "" : cmbMonth.Text),
                         chkIsAdjust.Checked,0
                          , Convert.ToInt32(cmblocation.SelectedValue)
                        , out varGetValidationMsg,objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID);

                    if (varGetValidationMsg == "")
                    {
                        Session["EmployeeShortFallAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                        Session["EmployeeShortFallAdjustment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        if ((Session["EmployeeShortFallAdjustment_Detail"] as DataSet).Tables[0].Rows.Count == 0)
                        {
                            lblRecordCount.Text = "";
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        }
                        else
                        {
                            lblRecordCount.Text = "No of Record(s) :" + (Session["EmployeeShortFallAdjustment_Detail"] as DataSet).Tables[0].Rows.Count;
                        }
                    }
                    else
                    {
                        ajxmngr.Alert(varGetValidationMsg);                        
                    }
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch(Exception ex)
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

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad)
        {
            try
            {
               
                if (Search_Detail_Information(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdEmployeeShortFallAdjustment.DataSource = (DataSet)Session["EmployeeShortFallAdjustment_Detail"];
                    grdEmployeeShortFallAdjustment.VirtualItemCount = (Session["EmployeeShortFallAdjustment_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdEmployeeShortFallAdjustment.DataBind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);

            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeShortFallAdjustment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["EmployeeShortFallAdjustment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Set_Edit_Delete_Column"] = true;
                   
                    Set_Default_Value_In_Controls();
                    

                    Set_Grid_Value_From_DataSet(true);
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAdjustmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeShortFallAdjustment), objLogin_Information.LoginRoleID, 0);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmblocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Payroll);

                    cmbAdjustmentType.SelectedValue = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_CFOT).ToString();
                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    cmbYear.SelectedValue = System.DateTime.Now.Year.ToString();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
                    GridColumnChange();
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                Update_Into_Detail_DataSet();
                if ((Session["EmployeeShortFallAdjustment_Detail"] as DataSet).Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No record found");
                    return;
                }

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();


                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Save_Detail_Information_HR_TEmployeeShortFallAdjustment(                       
                        objLogin_Information.LoginUserID,
                        (DataSet)Session["EmployeeShortFallAdjustment_Detail"],
                        Convert.ToInt32(cmbAdjustmentType.SelectedValue),
                        chkIsAdjust.Checked);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);

                    if(chkIsAdjust.Checked == true)
                    {
                        ajxmngr.Alert("Record deleted successfully");
                    }
                    else
                    {
                        ajxmngr.Alert("Record added successfully");
                    }
                   
                    Set_Grid_Value_From_DataSet(true);
                    
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    btnClear_Click(sender, e);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                chkIsAdjust.Checked = false;
                Set_Default_Value_In_Controls();
                
                Set_Grid_Value_From_DataSet(true);
                GridColumnChange();
                Set_Operation_Button();
                lblRecordCount.Text = "";
                EnabledDisableControl(false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);



            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
            }
        }

        protected void grdEmployeeShortFallAdjustment_PreRender(object sender, EventArgs e)
        {
             
        }

        protected void grdEmployeeShortFallAdjustment_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdEmployeeShortFallAdjustment.DataSource = (DataSet)Session["EmployeeShortFallAdjustment_Detail"];
            }
        }


        protected void grdEmployeeShortFallAdjustment_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {
            if (e.Item is GridHeaderItem)
            {
                GridHeaderItem headerItem = (GridHeaderItem)e.Item;
                if(chkIsAdjust.Checked == true)
                {
                    Label lb = (Label)headerItem.FindControl("lblheader");  //access Label inside HeaderTemplate 
                    lb.Text = "Delete";
                }
                else
                {
                    Label lb = (Label)headerItem.FindControl("lblheader");  //access Label inside HeaderTemplate 
                    lb.Text = "Add";
                }
               
            }

            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdEmployeeShortFallAdjustment, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);            
        }


        protected void grdEmployeeShortFallAdjustment_ItemCreated(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {

        }

        protected void grdEmployeeShortFallAdjustment_ItemCommand(object source, Telerik.Web.UI.GridCommandEventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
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
                Session["EmployeeShortFallAdjustment_Detail"] = null;
                Session["EmployeeShortFallAdjustment_Detail"] = (Session["EmployeeShortFallAdjustment_Detail_Original"] as DataSet).Copy();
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

            }
        }

        protected void grdEmployeeShortFallAdjustment_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdEmployeeShortFallAdjustment.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }
        protected void grdEmployeeShortFallAdjustment_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
        }

        protected void grdEmployeeShortFallAdjustment_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (Session["EmployeeShortFallAdjustment_Detail"] != null)
                {
                    foreach (DataRow row in (Session["EmployeeShortFallAdjustment_Detail"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdEmployeeShortFallAdjustment_Select] = true;
                    }

                }
                foreach (GridDataItem dataItem in grdEmployeeShortFallAdjustment.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (Session["EmployeeShortFallAdjustment_Detail"] != null)
                {
                    foreach (DataRow row in (Session["EmployeeShortFallAdjustment_Detail"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdEmployeeShortFallAdjustment_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdEmployeeShortFallAdjustment.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["EmployeeShortFallAdjustment_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeShortFallAdjustment].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeShortFallAdjustment].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            DataSet_Row[pconst_grdEmployeeShortFallAdjustment_Edit] = true;
                            Session["EmployeeShortFallAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["EmployeeShortFallAdjustment_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeShortFallAdjustment].Rows[e.Item.ItemIndex][pconst_grdEmployeeShortFallAdjustment_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeShortFallAdjustment].Rows[e.Item.ItemIndex][pconst_grdEmployeeShortFallAdjustment_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_EmployeeShortFallAdjustment].Rows[e.Item.ItemIndex][pconst_grdEmployeeShortFallAdjustment_Delete].ToString()));
                    Session["EmployeeShortFallAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            //Exit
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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TEmployeeShortFallAdjustment);
                        hdfSoftwareSubComponentID.Value = "";
                        //return;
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
                                    
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {

                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployee);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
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
                                                //varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }

                    }
                    break;
            }
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
        }

        #endregion
       

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode_.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (short)objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), "", txtOrganizationUnitCode_.Text.Trim(), 0, 0, 0, 0, true);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            //hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void imgbtnOrganizationUnitCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;

            if (Convert.ToInt32(cmbAdjustmentType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_CFOT))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                 (byte)BL_Common.Common.Enum_SituationID.Eighteen, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value)
                 , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                 );
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                 (byte)BL_Common.Common.Enum_SituationID.Twenty, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                 );
            }

            //    if (cmbAdjustmentType.SelectedValue == "1")
            //{

            //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
            //        (byte)BL_Common.Common.Enum_SituationID.Six, 0, 0, 0//Ou
            //        );
            //}
            //else 
            //{
            //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
            //       (byte)BL_Common.Common.Enum_SituationID.Seven, 0, 0, 0//Ou
            //       );
            //}
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }
        protected void imgbtnEmployee_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(cmbMonth.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Month.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
                return;
            }
            
            Set_Grid_Value_From_DataSet(false);
            EnabledDisableControl(true);

        }
       

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (Session["EmployeeShortFallAdjustment_Detail"] as DataSet);
                for (int i = 0; i < grdEmployeeShortFallAdjustment.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdEmployeeShortFallAdjustment.PageSize * grdEmployeeShortFallAdjustment.CurrentPageIndex) + i][pconst_grdEmployeeShortFallAdjustment_Select] = (grdEmployeeShortFallAdjustment.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                Session["EmployeeShortFallAdjustment_Detail"] = SQL_MyDataSet_Detail_Information;

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void GridColumnChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32(cmbAdjustmentType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_CFOT))
            {
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("Year").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("Month").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("DutyHours").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("TotalHrsToBeCompleted").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("TotalHrsCompleted").Visible = true;

                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("CFBalanceHrs").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("AdjustCFHours").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("LeaveBalanceDays").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("AdjustLeaveDays").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("Date").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("IsApproved").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("LeaveApplicationNo").Visible = false;
            }
            else if(Convert.ToInt32(cmbAdjustmentType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_TCfOTAndLeaveAdjustment_Leave))
            {
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("Year").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("Month").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("DutyHours").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("TotalHrsToBeCompleted").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("TotalHrsCompleted").Visible = true;

                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("CFBalanceHrs").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("AdjustCFHours").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("LeaveBalanceDays").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("AdjustLeaveDays").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("Date").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("IsApproved").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("LeaveApplicationNo").Visible = false;


            }
            else if(Convert.ToInt32(cmbAdjustmentType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.Hr_LeaveApplication))
            {
               

                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("Year").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("Month").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("DutyHours").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("TotalHrsToBeCompleted").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("TotalHrsCompleted").Visible = false;

                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("CFBalanceHrs").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("AdjustCFHours").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("LeaveBalanceHrs").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("AdjustLeaveHours").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("LeaveBalanceDays").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("AdjustLeaveDays").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("Date").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("IsApproved").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("LeaveApplicationNo").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("ModifyBy").Visible = false;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("ModificationDate").Visible = false;
              
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("Createdby").Visible = true;
                grdEmployeeShortFallAdjustment.MasterTableView.GetColumn("CreationDate").Visible = true;
            }

            grdEmployeeShortFallAdjustment.Rebind();
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["EmployeeShortFallAdjustment_Detail"] as DataSet);

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if ((Convert.ToBoolean(Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == "" ? "false" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"])) == true))
                {
                    int varEmployeeID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]);
                    string varEmployeeCode = Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeCode"]);
                    DateTime varDate = Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Date"]);

                    if (Convert.ToBoolean(Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceProcessed"]) == "" ? "false" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AttendanceProcessed"])) == true)
                    {
                        ajxmngr.Alert("Attendance has been processed. Cannot be Select for EmployeeCode:" + varEmployeeCode + " and Date:" + varDate.ToString("dd-MM-yyyy") + ".");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    bool varIsOTForm;
                    string varErrorMsg = "";
                    varIsOTForm = new BL_Common.Form_Common_Method().Get_EmployeeIsOTForm(varDate, varEmployeeID, 0, out varErrorMsg);

                    if (varErrorMsg != "")
                    {
                        ajxmngr.Alert(varErrorMsg);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (varIsOTForm == true)
                    {
                        ajxmngr.Alert("OT Form has been filled. Cannot be Select for EmployeeCode:" + varEmployeeCode + " and Date:" + varDate.ToString("dd-MM-yyyy") + ".");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }





            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void cmbAdjustmentType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            btnClear_Click(null, null);
           
        }

        public void EnabledDisableControl(bool IsbtnGetclick)
        {
            if(IsbtnGetclick)
            {
                cmbAdjustmentType.Enabled = false;
                cmbMonth.Enabled = false;
                cmbYear.Enabled = false;
                cmblocation.Enabled = false;
                txtOrganizationUnitCode.Enabled = false;
                imgbtnOrganizationUnitCode.Enabled = false;
                txtOrganizationUnit.Enabled = false;
                txtEmployeeCode.Enabled = false;
                imgbtnEmployee.Enabled = false;
                txtEmployee.Enabled = false;
                chkIsAdjust.Enabled = false;
                btnGetDetails.Enabled = false;
         //       btnSave
         //btnClear

            }
            else
            {
                    cmbAdjustmentType.Enabled = true;
                    cmbMonth.Enabled = true;
                    cmbYear.Enabled = true;
                    cmblocation.Enabled = true;
                    txtOrganizationUnitCode.Enabled = true;
                    imgbtnOrganizationUnitCode.Enabled = true;
                    txtOrganizationUnit.Enabled = true;
                    txtEmployeeCode.Enabled = true;
                    imgbtnEmployee.Enabled = true;
                    txtEmployee.Enabled = true;
                    chkIsAdjust.Enabled = true;
                    btnGetDetails.Enabled = true;

            }

        }
    }
}