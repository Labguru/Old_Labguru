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
using System.Configuration;

namespace DentaSoft.Reports1
{
    public partial class pg_rpt_hr_TPrintPay_Slip : System.Web.UI.Page
    {
        WS_MetaCube.WS_HR objWS_HR;
        WS_DentaSoft.WS_Reports objWS_Report;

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_TPrint_Slip, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_Hr_TProcess_Attendance"] = SQL_MyScreenInitialInformation_DataSet;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Fill_Combo();
                    cmbMonth.SelectedValue = objLogin_Information.ServerDate.Month.ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                  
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

        #region Fill_Combo

        protected void Fill_Combo()
        {   
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_Track_Pay_Slip, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 4);
            // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid,4);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, 0, 0);
        }
        #endregion
        private void Clear_Page_Control()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                //  cmbMonth.SelectedValue = "0";
                hdfDepartmentID.Value = "";
                txtDepartment.Text = "";
                txtDepartmentCode.Text = "";
                hdfSoftwareSubComponentID.Value = "";
                cmbMonth.SelectedValue = objLogin_Information.ServerDate.Month.ToString();
                cmbCategory.SelectedValue = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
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
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varSelectedMonth = "", varSelectedYear = "";
            // varSelectedMonth = (cmbMonth.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.Text);
            //varSelectedMonth = (cmbMonth.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblCode") as Label).Text);
            //varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            objWS_Report = new WS_DentaSoft.WS_Reports();

            try
            {
                if (cmbMonth.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Month.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                    return;
                }
                if (cmbCategory.SelectedValue == "0" || cmbCategory.SelectedValue == "")
                {
                    ajxmngr.Alert("Please Select Type.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                    return;
                }
                if (hdfEmployeeID.Value == "" || hdfEmployeeID.Value == "0")
                {
                    ajxmngr.Alert("Please provide Employee code");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    return;
                }
                string ApplicationPath = (Context.Server.MapPath(Context.Request.ApplicationPath));
                string varmonthYear = cmbMonth.SelectedItem.Text;
                string Month = varmonthYear.Substring(0, 3);
                string Year = varmonthYear;
                Year = Year.Substring(Year.Length - 4);

                var Status = BL_Common.Form_Common_Method.Check_UserSalaryLimit(objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitID,1,Convert.ToInt32(hdfEmployeeID.Value),Month,Convert.ToInt32(Year),0,0);
                if (Status != "")
                {
                    //btnSave.Enabled = false;
                    ajxmngr.Alert(Status);
                    return;
                }
                else
                {
                    ReportDocument myReportDocument = new ReportDocument();
                    //if (chkIsProfessional.Checked == true)
                    //{
                    //    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip_Professional.rpt"));//Professional
                    //}
                    //else
                    //{
                    //    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip.rpt"));
                    //}

                    if (Convert.ToInt32(cmbCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_common_EmployeeCategory.Professional))
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip_Professional.rpt"));//Professional
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip.rpt"));
                    }
                    //string Path = "/CompanyLogo/Logo.png";                
                    //myReportDocument.DataDefinition.FormulaFields["LogoPath"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + Path)) + "\"";


                    if (objWS_Report.Employee_PaySlip_new(this, myReportDocument, Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                                               Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                                                true, Month, Year, Convert.ToInt32(cmbCategory.SelectedValue), ApplicationPath) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return;
                    }
                }              

            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString() + "\n" + ex.Message + "\n" + ex.InnerException);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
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
            
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
              (byte)BL_Common.Common.Enum_SituationID.Ten, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value),
              objLogin_Information.LoginOrganizationUnitID,
              objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID //Ou
              );  //add 2 new parameter by rupesh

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

        protected void imgbtnDepartmentCode_Click(object sender, EventArgs e)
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
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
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

        protected void btnSendEmail_Click(object sender, EventArgs e)
        {
            ReportDocument myReportDocument = new ReportDocument();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (cmbMonth.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Month.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                    return;
                }

                if (hdfEmployeeID.Value == "" || hdfEmployeeID.Value == "0")
                {
                    ajxmngr.Alert("Please provide Employee code");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    return;
                }

                if (cmbCategory.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Type.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                    return;
                }

                
                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.PaySlip);
                string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                string varSelectedMonth = "", varSelectedYear = "", varMonthName = "";

                int varMonth = 0, varYear = 0;

                //varSelectedMonth = cmbMonth.SelectedItem.Text;
                //varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
                //varMonthName = Convert.ToString(cmbMonth.SelectedItem.Text);

                //varMonth = Convert.ToInt32(cmbMonth.SelectedItem.Value);
               // varYear = Convert.ToInt32((cmbMonth.Items[varMonth].FindControl("lblYear") as Label).Text);


                string varmonthYear = cmbMonth.SelectedItem.Text;
                string Month = varmonthYear.Substring(0, 3);
                string Year = varmonthYear;
                Year = Year.Substring(Year.Length - 4);

                string Status = BL_Common.Form_Common_Method.Check_UserSalaryLimit(objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitID, 1, Convert.ToInt32(hdfEmployeeID.Value), Month, Convert.ToInt32(Year), 0, 0);
                if (Status == "No Right to view the salary detail.")
                {
                    ajxmngr.Alert("No Right to send the Email.");
                    return;
                }
                else if(Status != "")
                {
                    ajxmngr.Alert(Status);
                    return;
                }
                else
                {
                    if (Convert.ToInt32(cmbCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_common_EmployeeCategory.Professional))
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip_Professional.rpt"));//Professional
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip.rpt"));
                    }

                    string Path = "/CompanyLogo/Logo.png";
                    myReportDocument.DataDefinition.FormulaFields["LogoPath"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + Path)) + "\"";


                    ExporttoDisk_Bulk(0, Convert.ToInt32(hdfEmployeeID.Value),
                        txtEmployee.Text,
                        Month, serverPhysicalFilePath, myReportDocument, Year, objLogin_Information.LoginUserID, Convert.ToInt32(cmbCategory.SelectedValue));

                    myReportDocument.Close();
                    myReportDocument.Dispose();


                    short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt;

                    BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                    objSMSTransactionDTO.TransactionNumber = "";
                    objSMSTransactionDTO.CustomerID = Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value);
                    objSMSTransactionDTO.OrganisationUnitID = 0;
                    objSMSTransactionDTO.SituationDescription = "Employee Pay Slip";
                    objSMSTransactionDTO.ScheduledOn = objLogin_Information.NullDate;
                    objSMSTransactionDTO.SMSTypeID = 1;
                    objSMSTransactionDTO.MessageText = "";
                    objSMSTransactionDTO.SentStatus = false;
                    objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                    objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                    objSMSTransactionDTO.BranchID = 0;
                    objSMSTransactionDTO.JobEntryNo = "";
                    objSMSTransactionDTO.DoctorID = 0;
                    objSMSTransactionDTO.IsManualEmail = true;//Email
                    objSMSTransactionDTO.FromMonthName = Month;
                    objSMSTransactionDTO.FromYear = Convert.ToInt32(Year);
                    BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);

                    ajxmngr.Alert("Email Sent Successfully.");
                }

                // bool varIsProfessional = chkIsProfessional.Checked;

                //if (varIsProfessional == true)
                //{
                //    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip_Professional.rpt"));//Professional
                //}
                //else
                //{
                //    myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip.rpt"));
                //}

                
            }
            catch (Exception ex)
            {
                myReportDocument.Close();
                    myReportDocument.Dispose();
                ajxmngr.Alert(ex.Message);
            }


        }

        private void ExporttoDisk_Bulk(int varDepartmentID, int varEmployeeID, string varEmployeeCode, string varMonth, string serverPhysicalFilePath, ReportDocument myReportDocument, string varYear, int varLoginUserID,int varEmployeeCategoryID )
        {             
            string varErrorMsg = "";
            int varError_Number = 0;
            try
            {
                if (varEmployeeID != 0)
                {
                    string varPDFPassword = varEmployeeCode.Substring(varEmployeeCode.Length - 4, 4);
                    if (varPDFPassword.Length == 4)
                    {


                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        string FolderPath = string.Empty;
                        string Directory = string.Empty;

                        objWS_Report = new WS_DentaSoft.WS_Reports();

                        bool varHasRecords;
                        myReportDocument = objWS_Report.Employee_PaySlip_new_new(Session, this, myReportDocument,
                        varDepartmentID, varEmployeeID, true, varMonth, varYear, varEmployeeCategoryID,out varHasRecords);

                        myReportDocument.Refresh();

                        if(varHasRecords == false)
                        {
                            varErrorMsg = "No Record Found";
                            throw new ApplicationException(varErrorMsg);

                        }
                        string varFormatEmployeeID = Convert.ToString(varEmployeeID).PadLeft(6, 'X');

                        FolderPath = serverPhysicalFilePath + varYear + "/" + varMonth + "/" + varFormatEmployeeID.ToUpper() + "_" + varMonth.ToUpper() + "_" + varYear.ToUpper() + ".PDF";
                        Directory = serverPhysicalFilePath + varYear + "/" + varMonth;
                        string AzurePath = varYear + "/" + varMonth;

                        string varServerFolderPath = string.Empty;
                        string varServerDirectory = string.Empty;

                        varServerFolderPath = FolderPath;
                        varServerDirectory = Directory;

                        string varPassword = Guid.NewGuid().ToString();
                        varPassword = varPassword + "_" + Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]);
                        if (File.Exists(varServerFolderPath))
                            File.Delete(varServerFolderPath);

                        if (!System.IO.Directory.Exists(varServerDirectory))
                        {
                            System.IO.Directory.CreateDirectory(varServerDirectory);
                        }
                        myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, varServerFolderPath);                        

                        if (File.Exists(varServerFolderPath))
                        {                           
                            new BL_Common.Form_Common_Method().SetPassword_PDF(varServerFolderPath, varPDFPassword);

                            WS_DentaSoft.WS_Account objWS_Account;
                            objWS_Account = new WS_DentaSoft.WS_Account();
                            varError_Number = objWS_Account.PM_ACC_TProcessEmployeePaymentReceipt_Export(0, 0, varEmployeeID, varServerFolderPath, varPassword, varLoginUserID,varMonth,Convert.ToInt32(varYear));
                            if (varError_Number != 0)
                            {
                                varErrorMsg = "File Path not updated.";
                                throw new System.ApplicationException(varErrorMsg);
                            }
                        }

                        // Azure Start 
                        new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.PaySlip, FolderPath, AzurePath, varServerDirectory);
                        //Azure End
                    }
                    else
                    {
                        varErrorMsg = "4 digit Employee Code  not found to Set password.";
                        throw new System.ApplicationException(varErrorMsg);
                    }


                }
                else
                {
                    varErrorMsg = "Employee ID not found.";
                    throw new System.ApplicationException(varErrorMsg);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
 

        protected void btnSendSMS_Click(object sender, EventArgs e)
        {
            ReportDocument myReportDocument = new ReportDocument();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (cmbMonth.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Month.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                    return;
                }

                if (hdfEmployeeID.Value == "" || hdfEmployeeID.Value == "0")
                {
                    ajxmngr.Alert("Please provide Employee code");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    return;
                }

                if (cmbCategory.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Category.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                    return;
                }
                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.PaySlip);
                string serverPhysicalFilePath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                //string varSelectedMonth = "", varSelectedYear = "", varMonthName = "";

                //int varMonth = 0, varYear = 0;

                //varSelectedMonth = cmbMonth.SelectedItem.Text;
                //varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
                //varMonthName = Convert.ToString(cmbMonth.SelectedItem.Text);

                //varMonth = Convert.ToInt32(cmbMonth.SelectedItem.Value);
                //varYear = Convert.ToInt32((cmbMonth.Items[varMonth].FindControl("lblYear") as Label).Text);

                string varmonthYear = cmbMonth.SelectedItem.Text;
                string Month = varmonthYear.Substring(0, 3);
                string Year = varmonthYear;
                Year = Year.Substring(Year.Length - 4);

                string Status = BL_Common.Form_Common_Method.Check_UserSalaryLimit(objLogin_Information.LoginUserID, objLogin_Information.LoginOrganizationUnitID, 1, Convert.ToInt32(hdfEmployeeID.Value), Month, Convert.ToInt32(Year), 0, 0);
                if (Status == "No Right to view the salary detail.")
                {
                    ajxmngr.Alert("No Right to send the SMS.");
                    return;
                }
                else if (Status != "")
                {
                    ajxmngr.Alert(Status);
                    return;
                }
                else
                {
                    if (Convert.ToInt32(cmbCategory.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_common_EmployeeCategory.Professional))
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip_Professional.rpt"));//Professional
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_PP_MEmployee_PaySlip.rpt"));
                    }

                    string Path = "/CompanyLogo/Logo.png";
                    myReportDocument.DataDefinition.FormulaFields["LogoPath"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + Path)) + "\"";


                    ExporttoDisk_Bulk(0, Convert.ToInt32(hdfEmployeeID.Value),
                        txtEmployee.Text,
                        Month, serverPhysicalFilePath, myReportDocument, Year, objLogin_Information.LoginUserID, Convert.ToInt32(cmbCategory.SelectedValue));

                    myReportDocument.Close();
                    myReportDocument.Dispose();


                    short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt;
                    string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID);
                    SMSMessageTemplate = SMSMessageTemplate.Replace("<<mmm_year>>", Month + "/" + Convert.ToString(Year));

                    BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                    objSMSTransactionDTO.TransactionNumber = "";
                    objSMSTransactionDTO.CustomerID = Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value);
                    objSMSTransactionDTO.OrganisationUnitID = 0;
                    objSMSTransactionDTO.SituationDescription = "Employee Pay Slip";
                    objSMSTransactionDTO.ScheduledOn = objLogin_Information.NullDate;
                    objSMSTransactionDTO.SMSTypeID = 1;
                    objSMSTransactionDTO.MessageText = SMSMessageTemplate;
                    objSMSTransactionDTO.SentStatus = false;
                    objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                    objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                    objSMSTransactionDTO.BranchID = 0;
                    objSMSTransactionDTO.JobEntryNo = "";
                    objSMSTransactionDTO.DoctorID = 0;
                    objSMSTransactionDTO.IsManualSMS = true;
                    objSMSTransactionDTO.FromMonthName = Month;
                    objSMSTransactionDTO.FromYear = Convert.ToInt32(Year);
                    BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);

                    ajxmngr.Alert("SMS Sent Successfully.");
                }


                
            }
            catch (Exception ex)
            {
                myReportDocument.Close();
                myReportDocument.Dispose();
                ajxmngr.Alert(ex.Message);
            }
        }

    
    }
}
