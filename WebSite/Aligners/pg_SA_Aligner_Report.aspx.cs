using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace DentaSoft.Reports1
{
    public partial class pg_SA_Aligner_Report : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Aligners objWS_Aligners;


        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Aligners, BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode, txtPatientEntryCode.ID, imgPatientEntry.ID, "", 0, "");
        }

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
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_Report.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SA_TAligner_Report);
                    Session["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    dtpStartingDate.SelectedDate = objLogin_Information.ServerDate.AddMonths(-1);
                    dtpEndingDate.SelectedDate = objLogin_Information.ServerDate;
                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    //btnGetDetail_Click(null, null);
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
        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStep, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_Stepes, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_LabTechnicianPerformance_Report, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.SA_TAligner_Report), objLogin_Information.LoginRoleID, 0);
            cmbReportType.Items.Insert(0, new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
            cmbReportType.SelectedValue = "0";
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdQueryRegistrationReport_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdQueryRegistrationReport.DataSource = (Session["SA_Aligner_Dashboard_Header"] as DataSet).Tables[0];
            }
        }



        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_Aligners = new WS_DentaSoft.WS_Aligners();
            try
            {
                if (cmbReportType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please select Report Type");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                    return;
                }
                ViewState["ExportToExcel"] = 0;
                bool ExportToExcel = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel_SP);
                ViewState["ExportToExcel"] = ExportToExcel;

                DataSet ds = new DataSet();
                ds = objWS_Aligners.Get_Patient_ALIGNERReport(txtPatientEntryCode.Text.Trim(), Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), Convert.ToInt32(cmbStep.SelectedValue == "" ? "0" : cmbStep.SelectedValue), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID,
                    Convert.ToInt32(cmbReportType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReportType.SelectedValue));

                grdQueryRegistrationReport.DataSource = ds;
                grdQueryRegistrationReport.VirtualItemCount = ds.Tables[0].Rows.Count;
                grdQueryRegistrationReport.DataBind();
                Session["SA_Aligner_Dashboard_Header"] = ds;
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record(s) Found.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQueryRegistrationReport);
                }
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
        }

        protected void grdQueryRegistrationReport_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdQueryRegistrationReport.Rebind();
        }


        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)

        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);



            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }

        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerReceipt);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {

                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {

                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDescription);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null); // PRODUCT
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                                if (hdfCustomerID.Value != "")
                                                {
                                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                        {

                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (hdfCustomerID.Value != "")
                                                {
                                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry:
                                        {
                                            if (varSearchComponent[2].ToString() == txtPatientEntryCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfPatientEntryID);
                                                varControlArrayList.Add(hdfPatientReferenceID);
                                                varControlArrayList.Add(txtPatientEntryCode);
                                                varControlArrayList.Add(txtPatient);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(null);



                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfPatientEntryID.Value != "")
                                                {
                                                    hdfReferenceCustomerID.Value = hdfCustomerID.Value;
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
                                                }
                                            }
                                        }
                                        break;
                                }

                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            dt = (Session["SA_Aligner_Dashboard_Header"] as DataSet).Tables[0].Copy();

            string FileName = "ALIGNER_REPORT";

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

        protected void imgPatientEntry_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPatientEntryCode_TextChanged(sender, e);
        }

        protected void txtPatientEntryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr,
                (short)BL_Common.Common.Enum_SoftwareComponent.Aligners, (short)BL_Common.Common.Enum_SoftwareSubComponent.SA_TPatientEntry, txtPatientEntryCode.Text.Trim(),
                false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPatientEntryCode.ID, out My_DataRow, 0, objLogin_Information.LoginReferenceID, txtPatientEntryCode.Text.Trim(),
                objLogin_Information.NullDate, 1, objLogin_Information.LoginOrganizationUnitID);


            hdfPatientEntryID.Value = My_DataRow["ID"].ToString();
            hdfPatientReferenceID.Value = My_DataRow["ReferenceID"].ToString();
            txtPatientEntryCode.Text = My_DataRow["TransactionNumber"].ToString();
            txtPatient.Text = My_DataRow["Patient"].ToString();


            ViewState["ImageButtonClicked"] = false;


            if (My_DataRow["TransactionNumber"].ToString() != "")
            {

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPatientEntryCode);
            }
        }

        protected void grdQueryRegistrationReport_ColumnCreated(object sender, GridColumnCreatedEventArgs e)
        {

            if (e.Column.UniqueName == "Imp. Date" ||
                e.Column.UniqueName == "Next Reminder" ||
                e.Column.UniqueName == "IMP Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.DataFormatString = "{0:d}";
            }

            if (e.Column.UniqueName == "Imp. Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 85;
            }

            if (e.Column.UniqueName == "Imp. No.")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }

            if (e.Column.UniqueName == "Patient ID")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }

            if (e.Column.UniqueName == "City")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }

            if (e.Column.UniqueName == "Aligners Stage")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }

            if (e.Column.UniqueName == "Aligner Units")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }

            if (
                e.Column.UniqueName == "Total Aligner Units")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 105;
            }

            if (e.Column.UniqueName == "Balance Units")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 110;
            }

            if (e.Column.UniqueName == "Next Reminder")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 100;
            }


            if (e.Column.UniqueName == "Fabrication Mode")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 140;
            }
            if (e.Column.UniqueName == "Year")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 42;
            }
            if (e.Column.UniqueName == "Quarter")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 80;
            }
            if (e.Column.UniqueName == "Month")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 80;
            }
            if (e.Column.UniqueName == "Week")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 50;
            }
            if (e.Column.UniqueName == "Entry Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 75;
            }
            if (e.Column.UniqueName == "Job Type")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 120;
            }
            if (e.Column.UniqueName == "Ref.Entry No")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }
            if (e.Column.UniqueName == "Code")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 95;
            }
            if (e.Column.UniqueName == "Customer")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 200;
            }
            if (e.Column.UniqueName == "Office Code")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 95;
            }
            if (e.Column.UniqueName == "Doctor")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 120;
            }
            if (e.Column.UniqueName == "Patient")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 200;
            }
            if (e.Column.UniqueName == "Product")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 200;
            }
            if (e.Column.UniqueName == "Job Desigin")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 95;
            }
            if (e.Column.UniqueName == "Tooth Count")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 80;
            }
            if (e.Column.UniqueName == "Status")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 110;
            }
            if (e.Column.UniqueName == "Expected Delivery Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 140;
            }
            if (e.Column.UniqueName == "Delivery Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }
            if (e.Column.UniqueName == "Product Code")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 85;
            }
            if (e.Column.UniqueName == "Product Group Code")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 115;
            }
            if (e.Column.UniqueName == "Product Group")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 200;
            }
            if (e.Column.UniqueName == "Product Category Code")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 130;
            }
            if (e.Column.UniqueName == "Product Category")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 200;
            }
            if (e.Column.UniqueName == "Entry By")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 140;
            }
            if (e.Column.UniqueName == "Organization Unit")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 150;
            }
            if (e.Column.UniqueName == "Creation Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 140;
            }
            if (e.Column.UniqueName == "Correction Reason")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 180;
            }
            if (e.Column.UniqueName == "Redo Reason")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 180;
            }
            if (e.Column.UniqueName == "Due Date")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 140;
            }
            if (e.Column.UniqueName == "Case Status")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 120;
            }
            if (e.Column.UniqueName == "Case Type")
            {
                GridBoundColumn boundColumn = e.Column as GridBoundColumn;
                boundColumn.HeaderStyle.Width = 90;
            }


        }

        protected void grdQueryRegistrationReport_ItemCommand(object source, GridCommandEventArgs e)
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
            grdQueryRegistrationReport.DataSource = "";
            grdQueryRegistrationReport.DataBind();
        }
        protected void grdQueryRegistrationReport_ItemCreated(object sender, GridItemEventArgs e)
        {
            //if (e.Item.ItemType == GridItemType.CommandItem)
            //{
            //    if (Convert.ToBoolean((Session["RPT_PP_JobEntryRegister_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
            //    {
            //        var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
            //        BtnExceltoExcel.Visible = false;
            //    } 
            //}
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if ((bool)ViewState["ExportToExcel"] == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }//End

        }
    }
}
