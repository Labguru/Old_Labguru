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

namespace DentaSoft.HR1
{
    public partial class pg_HR_Bonus_and_LeaveSalary : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Reports objWS_Report;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Report = new WS_DentaSoft.WS_Reports();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();

                    ViewState["ExportToExcel"] = 0;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();


                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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
        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.HR_Bonus_and_LeaveSalary), objLogin_Information.LoginRoleID, 0);


            cmbReportType.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
            cmbReportType.SelectedValue = "0";

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCalendar, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_MCompanyfinancialyear, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToByte(3), Convert.ToInt32(objLogin_Information.LoginCompanyID), false);
            cmbCalendar.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
            cmbCalendar.SelectedValue = objLogin_Information.LoginFinancialYearID.ToString();
        }

        #endregion


        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }
        private void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, hlnkHelp);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmplyeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfEmplyeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmplyeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEmplyeeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                        }
                                    }
                                    break;



                            }
                        }
                    }
                    break;
            }
        }


        protected void grdPayRoleReport_PreRender(object source, EventArgs e)
        {

        }

        protected void grdPayRoleReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPayRoleReport.DataSource = (ViewState["PayRoleReport"] as DataSet).Tables[0];
            }
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            objWS_Report = new WS_DentaSoft.WS_Reports();
            DataSet ds = new DataSet();

            if (Convert.ToInt32(cmbReportType.SelectedValue == "" ? "0" : cmbReportType.SelectedValue) == 0)
            {
                ajxmngr.Alert("Please Select Type... !");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                return;
            }
            if ((txtEmployeeCode.Text.Trim() == "") && cmbCalendar.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Financial Year !");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCalendar);
                return;
            }
            var Status = BL_Common.Form_Common_Method.Check_UserSalaryLimit(objLogin_Information.LoginUserID,  objLogin_Information.LoginOrganizationUnitID, 2, Convert.ToInt32(hdfEmplyeeID.Value), "", 0, Convert.ToInt32(cmbReportType.SelectedValue), Convert.ToInt32(cmbCalendar.SelectedValue));
            if (Status != "")
            {
                //btnSave.Enabled = false;
                ajxmngr.Alert(Status);
                return;
            }
            else
            {
                ds = objWS_Report.HR_Bonus_and_LeaveSalary
               (
               Convert.ToInt32(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue),
               Convert.ToInt32(hdfEmplyeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmplyeeID.Value),
               Convert.ToInt32(cmbCalendar.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCalendar.SelectedValue)
               );


                if (ds != null && ds.Tables.Count != 0)
                {
                    if (ds.Tables.Count != 0 || ds.Tables[0].Rows.Count != 0)
                    {
                        grdPayRoleReport.DataSource = ds;
                        grdPayRoleReport.DataBind();
                        ViewState["PayRoleReport"] = ds;
                        grdPayRoleReport.VirtualItemCount = (ViewState["PayRoleReport"] as DataSet).Tables[0].Rows.Count;
                        grdPayRoleReport.Rebind();

                        Session["PayRole"] = ds;
                    }
                    else
                    {
                        ajxmngr.Alert("No Record Found.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }
                }
                else
                {
                    ajxmngr.Alert("No Record Found.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
           
        }

        #region Clear_Page_Control

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {

                cmbReportType.SelectedValue = "0";
                hdfEmplyeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                grdPayRoleReport.DataSource = null;
                grdPayRoleReport.DataBind();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
              (byte)BL_Common.Common.Enum_SituationID.Ten, 0, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
              );

            ViewState["ImageButtonClicked"] = false;
            hdfEmplyeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmplyeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }


        protected void grdPayRoleReport_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {

        }

        protected void cmbReportType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (cmbReportType.SelectedValue != "0")
            {
                ViewState["ExportToExcel"] = 0;
                bool ExportToExcel = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel_SP);
                ViewState["ExportToExcel"] = ExportToExcel;
            }
            grdPayRoleReport.DataSource = "";
            grdPayRoleReport.DataBind();
        }



        protected void grdPayRoleReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdPayRoleReport.Rebind();
        }

        protected void grdPayRoleReport_ItemCommand(object source, GridCommandEventArgs e)
        {
            grdPayRoleReport.ExportSettings.FileName = cmbReportType.SelectedItem.Text;
        }

        protected void grdPayRoleReport_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if ((bool)ViewState["ExportToExcel"] == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
        }
    }
}
