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

namespace DentaSoft.Reports1
{
    public partial class pg_rpt_pp_LabTechnicianPerformance_Report : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReporttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report), objLogin_Information.LoginRoleID, 0);
            cmbReporttype.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
            cmbReporttype.SelectedValue = "0";
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Production);
        }

        #endregion

        protected void chkbxShowTime_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbxShowTime.Checked)
            {
                dtpEndingDate.DateInput.DateFormat = "dd-MM-yyyy h:mm tt";
                dtpStartingDate.DateInput.DateFormat = "dd-MM-yyyy h:mm tt";
                dtpEndingDate.DateInput.DisplayDateFormat = "dd-MM-yyyy h:mm tt";
                dtpStartingDate.DateInput.DisplayDateFormat = "dd-MM-yyyy h:mm tt";

                chkbxShowShift.Checked = false;
                chkbxShowShift.Enabled = false;

                chkbxShowShiftNotMatched.Checked = false;
                chkbxShowShiftNotMatched.Enabled = false;
            }
            else
            {
                chkbxShowShift.Checked = false;
                chkbxShowShiftNotMatched.Checked = false;

                chkbxShowShift.Enabled = true;
                chkbxShowShiftNotMatched.Enabled = true;
                dtpEndingDate.DateInput.DateFormat = "dd-MM-yyyy";
                dtpStartingDate.DateInput.DateFormat = "dd-MM-yyyy";
                dtpEndingDate.DateInput.DisplayDateFormat = "dd-MM-yyyy";
                dtpStartingDate.DateInput.DisplayDateFormat = "dd-MM-yyyy";

                if (dtpStartingDate.SelectedDate != null && dtpEndingDate.SelectedDate != null)
                {
                    dtpStartingDate.SelectedDate = dtpStartingDate.SelectedDate.Value.Date;
                    dtpEndingDate.SelectedDate = dtpStartingDate.SelectedDate.Value.Date;
                }
            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                hdfDepartmentID.Value = "";
                txtDepartmentCode.Text = "";
                txtDepartment.Text = "";
                cmbReporttype.SelectedValue = "0";
                hdfProcessID.Value = "";
                txtProcessCode.Text = "";
                txtProcess.Text = "";
                cmbLocation.SelectedValue = "0";
                grdLabTechnician.DataSource = "";
                grdLabTechnician.DataBind();
                chkbxShowShift.Checked = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReporttype);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, txtProcessCode, txtProcessCode.ID, imgbtnProcess.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartment.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Fill_Combo();

                    Set_Atribute_For_Search_Component_And_Link_Window();


                    dtpEndingDate.DateInput.DateFormat = "dd-MM-yyyy";
                    dtpStartingDate.DateInput.DateFormat = "dd-MM-yyyy";
                    dtpEndingDate.DateInput.DisplayDateFormat = "dd-MM-yyyy";
                    dtpStartingDate.DateInput.DisplayDateFormat = "dd-MM-yyyy";

                    dtpEndingDate.SelectedDate = objLogin_Information.ServerDate.Date;
                    dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.Date.AddDays(-7);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReporttype);

                }
                catch (Exception s)
                {
                    ajxmngr.Alert(s.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReporttype);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }

        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (cmbReporttype.SelectedValue == "0")
            {
                ajxmngr.Alert("Please select Report Type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReporttype);
                return;
            }
            try
            {
                ViewState["ExportToExcel"] = 0;
                bool ExportToExcel = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(cmbReporttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReporttype.SelectedValue), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel_SP);
                ViewState["ExportToExcel"] = ExportToExcel;
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_LabtechnicianPerformance_Report(
                                     objLogin_Information.LoginRoleTypeID,
                                     objLogin_Information.LoginUserID,
                                     objLogin_Information.LoginReferenceID,
                                     Convert.ToInt32(cmbReporttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReporttype.SelectedValue),
                                     Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                     Convert.ToInt32(hdfProcessID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProcessID.Value),
                                     Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                     0,
                                     Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                                     Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate), 0, chkbxShowTime.Checked,
                                     Convert.ToInt32(cmbLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLocation.SelectedValue),
                                      chkbxShowShift.Checked,
                                       chkbxShowShiftNotMatched.Checked);


                if (SQL_MyDataSet_Detail_Information != null)
                {
                    ViewState["LabTechnician"] = SQL_MyDataSet_Detail_Information;

                    grdLabTechnician.DataSource = SQL_MyDataSet_Detail_Information;
                    grdLabTechnician.VirtualItemCount = (ViewState["LabTechnician"] as DataSet).Tables[0].Rows.Count;
                    grdLabTechnician.Rebind();
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                        ajxmngr.Alert("No Records Found.");

                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                ajxmngr.Alert(ex.Message);
            }

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch (Exception r)
            {
                ajxmngr.Alert(r.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void imgbtnDepartment_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                hdfProcessID.Value = "";
                txtProcessCode.Text = "";
                txtProcess.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
            }
        }

        protected void imgbtnProcess_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProcessCode_TextChanged(sender, e);
        }

        protected void txtProcessCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfDepartmentID.Value == "")
            {
                ajxmngr.Alert("Please Provide Department");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                hdfDepartmentID.Value = "";
                txtDepartmentCode.Text = "";
                txtDepartment.Text = "";
                return;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, txtProcessCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProcessCode.ID, out My_DataRow,
            BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess,
            objLogin_Information.OrganizationLanguageID,
            objLogin_Information.LoginLanguageID,
            "",
            txtProcessCode.Text.Trim(),
            Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
            true);

            ViewState["ImageButtonClicked"] = false;
            hdfProcessID.Value = My_DataRow["ID"].ToString();
            txtProcessCode.Text = My_DataRow["Code"].ToString();
            txtProcess.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }

        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
                (byte)BL_Common.Common.Enum_SituationID.Ten, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = (My_DataRow["Description"].ToString());

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }

        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdLabTechnician_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdLabTechnician.DataSource = (ViewState["LabTechnician"] as DataSet).Tables[0];
            }
        }

        protected void grdLabTechnician_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdLabTechnician.Rebind();
        }

        protected void grdLabTechnician_ItemCreated(object sender, GridItemEventArgs e)
        { //Start Vivek 05.07.2019 restriction  User wise
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if ((bool)ViewState["ExportToExcel"] == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }//End
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobProcessRegister);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                                    {
                                        if (varSearchComponent[2].ToString() == txtProcessCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfProcessID);
                                            varControlArrayList.Add(txtProcessCode);
                                            varControlArrayList.Add(txtProcess);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfProcessID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkbxShowTime);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDepartmentID);
                                            varControlArrayList.Add(txtDepartmentCode);
                                            varControlArrayList.Add(txtDepartment);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfDepartmentID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProcessCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfEmployeeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfEmployeeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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

        protected void grdLabTechnician_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {
            if (e.Column.DataType.Name == "Decimal")
            {
                GridBoundColumn bndcol = (GridBoundColumn)e.Column;
                bndcol.Aggregate = GridAggregateFunction.Sum;
                bndcol.FooterText = " ";
                bndcol.FooterAggregateFormatString = "{0:n}";
                bndcol.DataFormatString = "{0:n}";
                bndcol.FooterStyle.Font.Bold = true;
            }

            if (e.Column.DataType.Name == "Int32")
            {
                GridBoundColumn bndcol = (GridBoundColumn)e.Column;
                bndcol.Aggregate = GridAggregateFunction.Sum;
                bndcol.FooterText = " ";
                //   bndcol.FooterAggregateFormatString = "{0:n}";
                //  bndcol.DataFormatString = "{0:n}";
                bndcol.FooterStyle.Font.Bold = true;
            }

            foreach (GridBoundColumn col in grdLabTechnician.MasterTableView.AutoGeneratedColumns)
            {
                if (col.UniqueName == "Employee Code" || col.UniqueName == "DOB" || col.UniqueName == "Department" || col.UniqueName == "Process" || col.UniqueName == "Employee"
                                    || col.UniqueName == "Gender" || col.UniqueName == "Work Location")
                {
                    //col.HeaderStyle.Width = Unit.Pixel(50);
                }
                else if (col.UniqueName == "Target Units")
                {
                    col.HeaderStyle.Width = Unit.Pixel(75);
                }
                else if (col.UniqueName == "Target Points")
                {
                    col.HeaderStyle.Width = Unit.Pixel(80);
                }
                else if (col.UniqueName == "Date")
                {
                    col.HeaderStyle.Width = Unit.Pixel(75);
                }
                else if (col.UniqueName == "New Units")
                {
                    col.HeaderStyle.Width = Unit.Pixel(70);
                }
                else if (col.UniqueName == "NJ Less Units")
                {
                    col.HeaderStyle.Width = Unit.Pixel(75);
                }
                else if (col.UniqueName == "New Points")
                {
                    col.HeaderStyle.Width = Unit.Pixel(70);
                }
                else if (col.UniqueName == "NJ Less Points")
                {
                    col.HeaderStyle.Width = Unit.Pixel(85);
                }
                else if (col.UniqueName == "OJ Points")
                {
                    col.HeaderStyle.Width = Unit.Pixel(62);
                }
                else if (col.UniqueName == "Total Points")
                {
                    col.HeaderStyle.Width = Unit.Pixel(75);
                }
                else if (col.UniqueName == "Point Adj. With Process")
                {
                    col.HeaderStyle.Width = Unit.Pixel(130);
                }
                else if (col.UniqueName == "Point Adj Without Process")
                {
                    col.HeaderStyle.Width = Unit.Pixel(150);
                }
                else if (col.UniqueName == "All Total Points")
                {
                    col.HeaderStyle.Width = Unit.Pixel(120);
                }
                else if (col.UniqueName == "Location")
                {
                    col.HeaderStyle.Width = Unit.Pixel(90);
                }
                else
                {
                    col.HeaderStyle.Width = Unit.Pixel(60);
                }
            }
        }

        protected void chkbxShowShift_CheckedChanged(object sender, EventArgs e)
        {

            if (chkbxShowShift.Checked)
            {
                chkbxShowShiftNotMatched.Checked = false;
                chkbxShowShiftNotMatched.Enabled = false;

                chkbxShowTime.Checked = false;
                chkbxShowTime.Enabled = false;
                dtpEndingDate.DateInput.DateFormat = "dd-MM-yyyy";
                dtpStartingDate.DateInput.DateFormat = "dd-MM-yyyy";
                dtpEndingDate.DateInput.DisplayDateFormat = "dd-MM-yyyy";
                dtpStartingDate.DateInput.DisplayDateFormat = "dd-MM-yyyy";

                if (dtpStartingDate.SelectedDate != null && dtpEndingDate.SelectedDate != null)
                {
                    dtpStartingDate.SelectedDate = dtpStartingDate.SelectedDate.Value.Date;
                    dtpEndingDate.SelectedDate = dtpStartingDate.SelectedDate.Value.Date;
                }
            }
            else
            {
                chkbxShowShiftNotMatched.Checked = false;
                chkbxShowShiftNotMatched.Enabled = true;

                chkbxShowTime.Checked = false;
                chkbxShowTime.Enabled = true;
            }
        }

        protected void chkbxShowShiftNotMatched_CheckedChanged(object sender, EventArgs e)
        {
            if (chkbxShowShiftNotMatched.Checked)
            {
                chkbxShowShift.Checked = false;
                chkbxShowShift.Enabled = false;

                chkbxShowTime.Checked = false;
                chkbxShowTime.Enabled = false;
                dtpEndingDate.DateInput.DateFormat = "dd-MM-yyyy";
                dtpStartingDate.DateInput.DateFormat = "dd-MM-yyyy";
                dtpEndingDate.DateInput.DisplayDateFormat = "dd-MM-yyyy";
                dtpStartingDate.DateInput.DisplayDateFormat = "dd-MM-yyyy";

                if (dtpStartingDate.SelectedDate != null && dtpEndingDate.SelectedDate != null)
                {
                    dtpStartingDate.SelectedDate = dtpStartingDate.SelectedDate.Value.Date;
                    dtpEndingDate.SelectedDate = dtpStartingDate.SelectedDate.Value.Date;
                }
            }
            else
            {
                chkbxShowShift.Checked = false;
                chkbxShowShift.Enabled = true;

                chkbxShowTime.Checked = false;
                chkbxShowTime.Enabled = true;
            }
        }
    }
}
