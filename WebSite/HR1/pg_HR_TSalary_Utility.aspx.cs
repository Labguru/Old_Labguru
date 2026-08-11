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

namespace DentaSoft.HR
{
    public partial class pg_HR_TSalary_Utility : System.Web.UI.Page
    {


        const byte pconstDataSet_Table_PP_MDepartment = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_MetaCube.WS_HR objWS_HR;
        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                throw ex;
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
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["SoftwareSubcomponentID"] = Request.QueryString["SoftwareSubcomponentID"];
                    ViewState["ProcessAttendanceID"] = Request.QueryString["ProcessAttendanceID"];
                    ViewState["ReferenceID"] = Request.QueryString["ReferenceID"];

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    lnkbtnViewErrorDetails.Visible = false;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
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
                Clear_Page_Control();

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            //ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            //string varSelectedMonth = "", varSelectedYear = "";
            //varSelectedMonth = cmbMonth.SelectedItem.Text;
            //varSelectedYear = (cmbMonth.Items[cmbMonth.SelectedIndex].FindControl("lblYear") as Label).Text;
            //if (cmbMonth.SelectedItem.Text != "")
            //{
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                (byte)BL_Common.Common.Enum_SituationID.Thirteen, 0, 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();


            if (hdfEmployeeID.Value != "")
            {

                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet objDS;
                objDS = objWS_HR.Process_Attendance_Employee_Search(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToInt32(ViewState["ProcessAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0,
                    Convert.ToDecimal(txtESIC.Text == "" ? "0" : txtESIC.Text));
                if (objDS.Tables[0].Rows.Count > 0 && objDS != null)
                {
                    if (cmbType.SelectedValue == "2")
                    {
                        txtESIC.Text = objDS.Tables[0].Rows[0]["ESIC"].ToString();
                        txtNetSalary.Text = objDS.Tables[0].Rows[0]["NetSalary"].ToString();
                        txtoldESIC.Text = objDS.Tables[0].Rows[0]["ESIC"].ToString();
                    }
                }
                else
                {
                    txtESIC.Text = "0";
                    txtNetSalary.Text = "0";
                    txtoldESIC.Text = "0";
                    hdfEmployeeID.Value = "";
                    txtEmployee.Text = "";
                    txtEmployeeDescription.Text = "";
                    ajxmngr.Alert("No Record(s) Found");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                }
            }
            else
            {
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                ajxmngr.Alert("No Record(s) Found");
            }

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                // Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProcessAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None), Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value));

            }
            //}
            //else
            //{
            //    ajxmngr.Alert("Please Select Month.");
            //    hdfEmployeeID.Value = "";
            //    txtEmployee.Text = "";
            //    txtEmployeeDescription.Text = "";
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
            //}
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            //Exit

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment);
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

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataSet)ViewState["HR_Process_Attendance_ErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void btnReCalculateAttendance_Click(object sender, EventArgs e)
        {
            if (hdfEmployeeID.Value != "")
            {
                if (cmbType.SelectedValue == "0")
                {
                    CalculateAttendance();
                }
                else
                {
                    Update_ESIC();
                }
            }
            else
            {
                ajxmngr.Alert("Please Select Employee.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }
        protected void CalculateAttendance()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if (cmbMonth.SelectedItem.Text == "")
                //{
                //    ajxmngr.Alert("Please Select Month.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                //    return;
                //}                
                objWS_HR = new WS_MetaCube.WS_HR();
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                string varGetErrorMsg = "";
                DataSet ds = new DataSet();
                ds = objWS_HR.Search_Process_Attendance_GetDetail(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), 0, "", "", 0, Convert.ToInt32(ViewState["ProcessAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), 1, out varGetErrorMsg, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, 0);

                if (varGetErrorMsg == "")
                {
                    if (ds != null)
                    {
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            ajxmngr.Alert("No Record Found");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnReCalculateAttendance);
                            ViewState["HR_Process_Attendance"] = ds;
                            ViewState["Edit_Row"] = true;
                        }
                        else
                        {
                            if (ds.Tables[0].Columns.Contains("IsSalaryProcessed") == true)
                            {
                                ajxmngr.Alert("Cannot be Re-Calculate, Salary process has been done.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnReCalculateAttendance);
                                return;
                            }
                            else
                            {
                                ViewState["HR_Process_Attendance"] = ds;
                                string varErrorMsg = "";
                                DataSet dsErrorDetails = new DataSet();
                                dsErrorDetails = objWS_HR.Check_Process_Attendance_Detail((ViewState["HR_Process_Attendance"] as DataSet),
                                                                                          Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).DataSetName),
                                                                                          Convert.ToString(((DataSet)ViewState["HR_Process_Attendance"]).Tables[0].TableName),
                                                                                          objLogin_Information.LoginUserID,
                                                                                          0,
                                                                                          out varErrorMsg);

                                if (varErrorMsg == "")
                                {
                                    if (dsErrorDetails.Tables[0].Rows.Count > 0)
                                    {
                                        ViewState["HR_Process_Attendance_ErrorDetails"] = dsErrorDetails;
                                        lnkbtnViewErrorDetails.Visible = true;
                                        ajxmngr.Alert("Incorrect data found in file.");
                                        return;
                                    }
                                    else
                                    {
                                        lnkbtnViewErrorDetails.Visible = false;
                                        ViewState["Edit_Row"] = true;
                                        ajxmngr.Alert("Re - Calculate successfully for given Employee");
                                    }
                                }
                                else
                                {
                                    ajxmngr.Alert(varErrorMsg);
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        ajxmngr.Alert("No Record Found");
                    }
                }
                else
                {
                    ajxmngr.Alert(varGetErrorMsg);
                }
            }
            catch (Exception ee)
            {
                ajxmngr.Alert(ee.Message);
            }
        }

        protected void cmbType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbType.SelectedValue == "2")
            {
                lblESIC.Visible = true;
                txtESIC.Visible = true;
                txtNetSalary.Visible = true;
                lbloldESIC.Visible = true;
                txtoldESIC.Visible = true;
                lblNetSalary.Visible = true;
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                txtoldESIC.Text = "0";
                txtESIC.Text = "0";
                txtNetSalary.Text = "0";
                lnkbtnViewErrorDetails.Visible = false;
                ViewState["HR_Process_Attendance_ErrorDetails"] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtESIC);
            }
            else
            {
                lblESIC.Visible = false;
                txtESIC.Visible = false;
                txtNetSalary.Visible = false;
                txtoldESIC.Visible = false;
                lblNetSalary.Visible = false;
                lbloldESIC.Visible = false;
                txtoldESIC.Text = "0";
                txtESIC.Text = "0";
                txtNetSalary.Text = "0";
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                lnkbtnViewErrorDetails.Visible = false;
                ViewState["HR_Process_Attendance_ErrorDetails"] = null;
            }
        }



        protected void Update_ESIC()
        {
            if (Page.IsValid)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                objWS_HR = new WS_MetaCube.WS_HR();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (cmbType.SelectedValue == "2" && Convert.ToDecimal(txtESIC.Text == "" ? "0" : txtESIC.Text) == 0)
                {
                    ajxmngr.Alert("Please select ESIC Amount");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtESIC);
                    return;
                }
                try
                {
                    //*** Screen wise changes for parameters 
                    varError_Number = objWS_HR.Update_ESIC(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToInt32(ViewState["ProcessAttendanceID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(cmbType.SelectedValue == "" ? "0" : cmbType.SelectedValue),
                    Convert.ToDecimal(txtESIC.Text == "" ? "0" : txtESIC.Text));
                    if (varError_Number == 0)
                    {
                        if (cmbType.SelectedValue == "1")
                        {
                            ajxmngr.Alert("Process Attendance removed successfully for given employee");
                        }
                        else
                        {
                            ajxmngr.Alert("ESIC updated successfully for given employee");
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

            }
        }
    }
}                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               