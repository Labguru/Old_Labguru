using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.HR1
{
    public partial class pg_hr_TSyncAttendance : System.Web.UI.Page
    {
        WS_MetaCube.WS_HR objWS_HR;

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            dtpFromDate.SelectedDate = objLogin_Information.ServerDate;
            dtpToDate.SelectedDate = objLogin_Information.ServerDate;

        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartmentCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
        }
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TSyncAttendance, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TSyncAttendance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Value_To_DateTime_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                   
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);

                    lnkbtnViewErrorDetails.Visible = false;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }


        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow, 
               // 1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
                (byte)BL_Common.Common.Enum_SituationID.One, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), 0
                , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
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

        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();

            if (hdfDepartmentID.Value != "")
            {
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void imgbtnDepartmentCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (txtEmployeeCode.Text == "")
            {
                ajxmngr.Alert("Please Provide Employee.");
                //ajxmngr.Alert("Cannot be synched attendance of more than 1 day without employee code.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }

            if (dtpFromDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please provide From Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                return;
            }
            if(dtpToDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please provide To Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }
            if(dtpToDate.SelectedDate < dtpFromDate.SelectedDate)
            {
                ajxmngr.Alert("To Date cannot be less than From Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }

            if (dtpToDate.SelectedDate > objLogin_Information.ServerDate.Date)
            {
                ajxmngr.Alert("To Date cannot be greater than to server Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }

            DateTime varFromDate =  Convert.ToDateTime(dtpFromDate.SelectedDate);
            DateTime varToDate = Convert.ToDateTime(dtpToDate.SelectedDate);
            //  if(txtEmployeeCode.Text == "" && (varToDate - varFromDate).TotalDays > 0 )
            //if (txtEmployeeCode.Text == "")
            //{
            //    ajxmngr.Alert("Please Provide Employee.");
            //    //ajxmngr.Alert("Cannot be synched attendance of more than 1 day without employee code.");
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            //    return;
            //}
            if (txtEmployeeCode.Text != "" && (varToDate - varFromDate).TotalDays > 30)
            {                
                ajxmngr.Alert("Cannot be synched attendance for more than 30 days.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }

            DateTime dtLastSalaryProcessedDate;
            //if(objLogin_Information.LastSalaryProcessedYear == 0  && objLogin_Information.LastSalaryProcessedMonth == 0)
            //{
            //    dtLastSalaryProcessedDate = objLogin_Information.NullDate;
            //}
            //else
            //{
            //    dtLastSalaryProcessedDate = new DateTime(objLogin_Information.LastSalaryProcessedYear, objLogin_Information.LastSalaryProcessedMonth, 1);
            //}
            if(Convert.ToString(hdfEmployeeID.Value) == "" || Convert.ToString(hdfEmployeeID.Value) == "0")
            {
                ajxmngr.Alert("EmployeeID not found");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }

            string varErrorMsg = "";
            dtLastSalaryProcessedDate = new BL_Common.Form_Common_Method().Get_EmployeeLastSalaryProcessedDate(Convert.ToInt32(hdfEmployeeID.Value), out varErrorMsg);

            if (varErrorMsg != "")
            {
                ajxmngr.Alert(varErrorMsg);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }


            DateTime dtFromDate;
            DateTime dtToDate;
            dtFromDate = new DateTime(varFromDate.Year, varFromDate.Month, 1);
            dtToDate = new DateTime(varToDate.Year, varToDate.Month, 1);

            if (varToDate.Date < dtLastSalaryProcessedDate.Date)
            {
                ajxmngr.Alert("From Date or To Date Cannot be less than Last Salary Processed Date:" + CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(dtLastSalaryProcessedDate.Month) + " " + Convert.ToString(dtLastSalaryProcessedDate.Year));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                return;
            }

            DataSet dsErrorDetails;

            dsErrorDetails = objWS_HR.HR_SyncAttendance_Check_Detail_Information(Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), txtEmployeeCode.Text);

            if (dsErrorDetails != null && dsErrorDetails.Tables[0].Rows.Count > 0)
            {
                ViewState["HR_TEmployeeSyncAttendance_UploadErrorDetails"] = dsErrorDetails;

                lnkbtnViewErrorDetails.Visible = true;
                ajxmngr.Alert("Incorrect data found in file.");
                return;

            }

            try
            {
  
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                string varRefCode = "";
                if (txtEmployeeCode.Text != "")
                {
                    //varRefCode = new String('0', 8 - txtEmployeeCode.Text.Length);
                   // varRefCode = varRefCode + txtEmployeeCode.Text;

                    varRefCode = txtEmployeeCode.Text.Trim();
                }
                string varCallingSource =  ConfigurationManager.AppSettings["CallingSource"].ToString();//Srinivas
                DataSet dsNetxs = new BL_Common.Form_Common_Method().Import_SyncAttendanceData(varCallingSource,Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), varRefCode, "usp_SyncAttendance_NetxsBiometricsData", BL_Common.Login_Information.varConnectionString_Netxs);

                DataSet dsNitgenAccessManager = new BL_Common.Form_Common_Method().Import_SyncAttendanceData(varCallingSource,Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate), varRefCode, "usp_SyncAttendance_NitgenAccessManagerBiometricsData", BL_Common.Login_Information.varConnectionString_NitgenAccessManager);

                if (dsNetxs.Tables[0].Rows.Count > 0 || dsNitgenAccessManager.Tables[0].Rows.Count > 0)
                {
                    string varMessage = new BL_Common.Form_Common_Method().Save_SyncAttendanceToLabguru(objLogin_Information.LoginUserID, dsNetxs.Tables[0], dsNitgenAccessManager.Tables[0]);

                    if (varMessage == "")
                    {
                        lnkbtnViewErrorDetails.Visible = false;
                        lblMessage.Text = "Records synched Successfully.";
                    }
                    else
                    {
                        ajxmngr.Alert("Records not synced successfully. " + varMessage);
                        lblMessage.Text = "Records not synched Successfully. " + varMessage;
                    }
                }
                else
                {
                    ajxmngr.Alert("No records found to sync attendance data");
                    lblMessage.Text = "";
                }
            }
            catch(Exception ex)
            {
                ajxmngr.Alert("Error... " +ex.Message);
                lblMessage.Text = "Error..."+ex.Message;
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
                                                    hdfEmployeeID.Value = "";
                                                    txtEmployeeCode.Text = "";
                                                    txtEmployee.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {

                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployee);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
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

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataSet)ViewState["HR_TEmployeeSyncAttendance_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }
    }
}