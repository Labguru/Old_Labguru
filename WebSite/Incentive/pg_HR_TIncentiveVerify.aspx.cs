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
    public partial class pg_hr_TIncentiveVerify : System.Web.UI.Page
    {


        WS_MetaCube.WS_HR objWS_HR;

        private void Clear_Page_Control()
        {
            try
            {
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                cmbMonth.SelectedValue = "0";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";
                lblRecordCount.Text = "";
                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;
                btnGetDetails.Enabled = true;
                btnSave.Enabled = true;
                cmbMonth.Enabled = true;
                dtpFromDate.Enabled = true;
                dtpToDate.Enabled = true;
                cmbIncentiveType.Items.Clear();
                cmbParentIncentiveType.SelectedValue = "0";
                Set_Default_Value_In_Controls();


                BL_Common.Grid_Common_Function.Clear_Grid(grdVerifyIncentive);
                (ViewState["HR_TIncentiveVerify"] as DataSet).Tables[0].Rows.Clear();


                grdVerifyIncentive.DataSource = ViewState["HR_TIncentiveVerify"] as DataSet;
                grdVerifyIncentive.DataBind();
                hdfSoftwareSubComponentID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                BL_Common.Grid_Common_Function.Clear_Grid(grdVerifyIncentive);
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


        protected void grdVerifyIncentive_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdVerifyIncentive.Rebind();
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
                    ViewState["ExportToExcel"] = false;
                    Set_Default_Value_In_Controls();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Screen_Initial_Information_pg_hr_TIncentiveVerify"] = SQL_MyScreenInitialInformation_DataSet;

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdVerifyIncentive);
                    ViewState["HR_TIncentiveVerify"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdVerifyIncentive.VirtualItemCount = (ViewState["HR_TIncentiveVerify"] as DataSet).Tables[0].Rows.Count;
                    grdVerifyIncentive.Rebind();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);


                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Page_Locking_Setup();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbParentIncentiveType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, 0, 0);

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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbIncentiveType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerify, Convert.ToInt32(cmbParentIncentiveType.SelectedValue), 1);

            if (cmbIncentiveType.Items.Count > 1)
            {
                cmbIncentiveType.Items.Insert(0, new RadComboBoxItem("All", "0"));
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

            }

        }
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
        }


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Screen_Initial_Information_pg_hr_TIncentiveVerify"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Screen_Initial_Information_pg_hr_TIncentiveVerify"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion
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
            //string varSelectedMonth = "", varSelectedYear = "";
            //varSelectedMonth = (cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue);
            //varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            try
            {
                if (cmbParentIncentiveType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Parent Incentive Type.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbParentIncentiveType);
                    return;
                }

                //if (cmbIncentiveType.SelectedValue == "0")
                //{
                //    ajxmngr.Alert("Please Select Incentive Type.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbIncentiveType);
                //    return;
                //}
                //if (cmbMonth.SelectedValue == "0")
                //{
                //    ajxmngr.Alert("Please Select Month.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                //    return;
                //}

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

                //if (varFromDate.Date.Month != Convert.ToInt32(varSelectedMonth) || varFromDate.Date.Year != Convert.ToInt32(varSelectedYear))
                //{
                //    ajxmngr.Alert("Selected From Date should fall in of selected month");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                //    return;
                //}

                //if (varToDate.Date.Month != Convert.ToInt32(varSelectedMonth) || varToDate.Date.Year != Convert.ToInt32(varSelectedYear))
                //{
                //    ajxmngr.Alert("Selected To Date should fall in of selected month");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                //    return;
                //}


                if (cmbIncentiveType.SelectedValue != "0") // need to add if new items added
                {
                    short varSSIID = 0;
                    if (Convert.ToInt16(cmbIncentiveType.SelectedValue) == 1)
                    {
                        varSSIID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerif_Type1);
                    }
                    else if (Convert.ToInt16(cmbIncentiveType.SelectedValue) == 2)
                    {
                        varSSIID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerif_Type2);
                    }
                    else if (Convert.ToInt16(cmbIncentiveType.SelectedValue) == 3)
                    {
                        varSSIID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerif_Type3);
                    }
                    else if (Convert.ToInt16(cmbIncentiveType.SelectedValue) == 4)
                    {
                        varSSIID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerif_Type4);
                    }
                    else if (Convert.ToInt16(cmbIncentiveType.SelectedValue) == 5)
                    {
                        varSSIID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerif_Type5);
                    }
                    else if (Convert.ToInt16(cmbIncentiveType.SelectedValue) == 6)
                    {
                        varSSIID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerif_Type6);
                    }
                    else if (Convert.ToInt16(cmbIncentiveType.SelectedValue) == 7)
                    {
                        varSSIID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerif_Type7);
                    }
                    else if (Convert.ToInt16(cmbIncentiveType.SelectedValue) == 8)
                    {
                        varSSIID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentiveVerif_Type8);
                    }

                    ViewState["ExportToExcel"] = 0;
                    bool ExportToExcel = BL_Common.Form_Common_Method.Check_For_Security(varSSIID, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel_SP);
                    ViewState["ExportToExcel"] = ExportToExcel;
                }

                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet ds = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                ds = objWS_HR.Search_Verify_Incentive_GetDetail(
                  Convert.ToInt32(cmbParentIncentiveType.SelectedValue), Convert.ToInt32(cmbIncentiveType.SelectedValue),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                                                    varFromDate, varToDate, Convert.ToInt32(BL_Common.Common.Enum_SituationID.None)
                                                                    , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID,objLogin_Information.LoginOrganizationUnitID);


                if (ds.Tables[0].Rows.Count == 0)
                {

                    ajxmngr.Alert("No Record Found");

                    lblRecordCount.Visible = false;
                    lblRecordCount.Text = "No Records Found";

                }
                lblRecordCount.Text = "No of Record(s) : " + ds.Tables[0].Rows.Count;
                ViewState["HR_TIncentiveVerify"] = ds;
                grdVerifyIncentive.DataSource = ds;
                grdVerifyIncentive.VirtualItemCount = (ViewState["HR_TIncentiveVerify"] as DataSet).Tables[0].Rows.Count;
                grdVerifyIncentive.Rebind();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);



            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                //1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
                (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, objLogin_Information.LoginOrganizationUnitID
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }


        }


        protected void grdVerifyIncentive_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdVerifyIncentive.DataSource = (ViewState["HR_TIncentiveVerify"] as DataSet).Tables[0];
            }
        }
        protected void grdVerifyIncentive_ExcelExportCellFormatting(object source, ExcelExportCellFormattingEventArgs e)
        {

        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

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

                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis);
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
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

        protected void grdVerifyIncentive_PreRender(object sender, EventArgs e)
        {

        }

        protected void gridBtnExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel(ViewState["HR_TIncentiveVerify"] as DataSet);
        }
        private void ExportToExcel(DataSet MyDataset)
        {
            DataTable dt = new DataTable();

            dt = MyDataset.Tables[0].Copy();

            string FileName = "Incentive Verification";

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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                SQL_MyDataSet_Detail_Information = (ViewState["HR_TIncentiveVerify"] as DataSet);
                for (int i = 0; i < grdVerifyIncentive.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdVerifyIncentive.PageSize * grdVerifyIncentive.CurrentPageIndex) + i]["Select"] = (grdVerifyIncentive.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["HR_TIncentiveVerify"] = SQL_MyDataSet_Detail_Information;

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


        protected void btnSave_Click(object sender, EventArgs e)
        {
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();


          

            if ((ViewState["HR_TIncentiveVerify"] as DataSet).Tables[0].Rows.Count > 0)
            {
                Update_Into_Detail_DataSet();

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((ViewState["HR_TIncentiveVerify"] as DataSet).Tables[0], "Select") == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdVerifyIncentive);
                    ajxmngr.Alert("Please select atleast 1 record");
                    return;
                }

                try
                {
                    DateTime varFromDate = Convert.ToDateTime(dtpFromDate.SelectedDate);
                    DateTime varToDate = Convert.ToDateTime(dtpToDate.SelectedDate);

                    varError_Number = objWS_HR.Save_Verify_Incentive(
                               (ViewState["HR_TIncentiveVerify"] as DataSet),
                                 Convert.ToInt32(cmbParentIncentiveType.SelectedValue), Convert.ToInt32(cmbIncentiveType.SelectedValue),
                               objLogin_Information.LoginUserID, Convert.ToInt32(BL_Common.Common.Enum_SituationID.None), varFromDate, varToDate);


                    if (varError_Number == 0)
                    {
                        ajxmngr.Alert("Verification Success");
                        btnClear_Click(null, null);

                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_HR = null;

                }
            }
            else
            {
                ajxmngr.Alert("Nothing to Verify");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void imgbtnOrganizationUnitCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
        }
        protected void grdVerifyIncentive_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by Amit on 29-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                try
                {
                    if ((bool)ViewState["ExportToExcel"] == false)
                    {
                        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                        BtnExceltoExcel.Visible = false;
                    }
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);

                    throw;
                }
            }
        }


    }
}