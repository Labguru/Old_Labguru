using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using Telerik.Web.UI;

namespace DentaSoft.HR
{
    public partial class pg_HR_TOTForm : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_TOTForm = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;

        #endregion



        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["HR_TOTForm_DataSet"] == null ? null : (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_TOTForm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_TOTForm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["OTID"] = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["OTID"].ToString();
                txtCode.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                chkIsFromBulk.Checked = Convert.ToBoolean((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["IsFromBulk"].ToString());
                hdfEmployeeID.Value = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtEmployee.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployeeDescription.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Employee"].ToString();

                hdfDepartmentID.Value = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();
                txtDepartmentCode.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["DepartmentCode"].ToString();
                txtDepartment.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Department"].ToString();

                //if ((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["OTType"].ToString() == "3")
                //{
                //    lblTimeIn.Text = "Time In";
                //    lblTimeOut.Text = "Time Out";

                //if ((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Timein"].ToString() == DBNull.Value.ToString())
                //{
                //    txtTimeIn.Text = "";
                //}
                //else
                //{
                //    txtTimeIn.Text = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Timein"]).ToString("hh:mm tt");
                //}


                //if ((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeOut"].ToString() == DBNull.Value.ToString())
                //{
                //    txtTimeOut.Text = "";
                //}
                //else
                //{
                //    txtTimeOut.Text = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeOut"]).ToString("hh:mm tt");
                //}
                //}
                //else
                //{
                //lblTimeIn.Text = "Day 1 Time In";
                //lblTimeOut.Text = "Day 2 Time Out";
                lblTimeIn.Text = "Time In";
                lblTimeOut.Text = "Time Out";

                if ((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Timein"].ToString() == DBNull.Value.ToString())
                {
                    ViewState["txtTimeIn"] = "";
                    txtTimeIn.Text = "";
                }
                else
                {
                    ViewState["txtTimeIn"] = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Timein"]).ToString();
                    txtTimeIn.Text = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Timein"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                }


                if ((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeOut"].ToString() == DBNull.Value.ToString())
                {
                    ViewState["txtTimeOut"] = "";
                    txtTimeOut.Text = "";
                }
                else
                {
                    ViewState["txtTimeOut"] = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeOut"]).ToString();
                    txtTimeOut.Text = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeOut"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                }
                //}
                if ((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalTime"].ToString() == DBNull.Value.ToString())
                {
                    txtTotalTime.Text = "";
                }
                else
                {
                    string varTotalTime = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalTime"].ToString();
                    string varTime = varTotalTime.Split(' ')[1];
                    txtTotalTime.Text = varTime.Split(':')[0] + ":" + varTime.Split(':')[1];
                }

                txtTotalUnit.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalUnits"].ToString() == "" ? "0.00" : Convert.ToString(Math.Round(Convert.ToDecimal((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalUnits"].ToString()), 2));
                txtTotalUnitOT.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalUnitsOT"].ToString() == "" ? "0.00" : Convert.ToString(Math.Round(Convert.ToDecimal((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalUnitsOT"].ToString()), 2));

                if ((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["OTHrs"].ToString() == DBNull.Value.ToString())
                {
                    txtOThrs.Text = "";
                }
                else
                {
                    txtOThrs.Text = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["OTHrs"]).ToString("HH:mm");
                }
                // txtTimeIn.Text = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeIn"]).ToString("hh:mm tt");
                //  txtTimeOut.Text = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeOut"]).ToString("hh:mm tt");
                //txtTotalTime.Text = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalTime"]).ToString("hh:mm");
                //txtTotalUnit.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalUnits"].ToString();
                dtpStartingDate.SelectedDate = Convert.ToDateTime((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Date"].ToString());
                cmbOTType.SelectedValue = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["OTType"].ToString();
                
                lblModifyBy.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows.Count.ToString();

                chkIsApproveByRM.Checked = Convert.ToBoolean((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["IsApproveRM"].ToString());
                hdfApproveByRMID.Value = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["ApproveByRMID"].ToString();
                txtApproveByRM.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["RMCode"].ToString();
                txtApproveByRMDescription.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["RMDescp"].ToString();

                chkIsApproveByHR.Checked = Convert.ToBoolean((ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["IsApproveHR"].ToString());
                hdfApproveByHRID.Value = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["ApproveByHRID"].ToString();
                txtApproveByHR.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["HRCode"].ToString();
                txtApproveByHRDescription.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["HRDescp"].ToString();
                lblSource.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Source"].ToString();
                lblIsRejected.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["IsRejectedRM"].ToString();
                lblRejectedBy.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["RejectBy"].ToString();
                lblRejectedByDate.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["RejectByRMDate"].ToString();
                cmbOTReason.SelectedValue = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["ReasonID"].ToString();
                txtRemark.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtApplicable_For.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Applicable_For"].ToString();
                if (lblSource.Text=="Mobile")
                {
                    lblCreatedBy.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                }
                else
                {
                    lblCreatedBy.Text = (ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                }
                if (chkIsApproveByRM.Checked)
                {
                    txtApproveByRM.Enabled = true;
                    imgbtnApproveByRM.Enabled = true;
                }
                else
                {
                    txtApproveByRM.Enabled = false;
                    imgbtnApproveByRM.Enabled = false;
                }

                if (chkIsApproveByHR.Checked)
                {
                    txtApproveByHR.Enabled = true;
                    imgbtnApproveByHR.Enabled = true;
                }
                else
                {
                    txtApproveByHR.Enabled = false;
                    imgbtnApproveByHR.Enabled = false;
                }

                if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                {
                    dtpStartingDate.Enabled = false;
                    txtEmployee.Enabled = false;
                    cmbOTType.Enabled = false;
                }
                else
                {
                    dtpStartingDate.Enabled = true;
                    txtEmployee.Enabled = true;
                    cmbOTType.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_TOTForm_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Date"] = dtpStartingDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["EmployeeID"] = hdfEmployeeID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtEmployee.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Employee"] = txtEmployeeDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["OTType"] = cmbOTType.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["DepartmentID"] = hdfDepartmentID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["DepartmentCode"] = txtDepartmentCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Department"] = txtDepartment.Text;

                DateTime varDateTimeIn, varDateTimeOut, varDateTimeOThrs;//varDateTimeTotal

                //TimeSpan varTimeIn = new TimeSpan();
                //TimeSpan varTimeOut = new TimeSpan();
                //TimeSpan varTotalTime = new TimeSpan();
                TimeSpan varOThrs = new TimeSpan();
                string varTotalTime = "";
                //Time In and Time Out
                //if (cmbOTType.SelectedValue == "3")
                //{
                //    varTimeIn = Convert.ToDateTime(dtpStartingDate.SelectedDate.Value.ToShortDateString() + " " + txtTimeIn.Text).TimeOfDay;
                //    varDateTimeIn = dtpStartingDate.SelectedDate.Value;
                //    varDateTimeIn = varDateTimeIn.AddMinutes(varTimeIn.TotalMinutes);


                //    varTimeOut = Convert.ToDateTime(dtpStartingDate.SelectedDate.Value.ToShortDateString() + " " + txtTimeOut.Text).TimeOfDay;
                //    varDateTimeOut = dtpStartingDate.SelectedDate.Value;
                //    varDateTimeOut = varDateTimeOut.AddMinutes(varTimeOut.TotalMinutes);

                //    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeIn"] = varDateTimeIn;
                //    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeOut"] = varDateTimeOut;
                //}
                //else
                //{
                //varDateTimeIn = Convert.ToDateTime(txtTimeIn.Text);
                //varDateTimeOut = Convert.ToDateTime(txtTimeOut.Text);

                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeIn"] = varDateTimeIn;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TimeOut"] = varDateTimeOut;
                //}

                DateTime varDefaultDate;
                varDefaultDate = Convert.ToDateTime("1900-01-01");
                //Total Time  
                if (txtTotalTime.Text != "")
                {
                    //varTotalTime = Convert.ToDateTime(varDefaultDate.ToShortDateString() + " " + txtTotalTime.Text).TimeOfDay;
                    //varDateTimeTotal = varDefaultDate;
                    //varDateTimeTotal = varDateTimeTotal.AddMinutes(varTotalTime.TotalMinutes);

                    varTotalTime = varDefaultDate.ToShortDateString() + " " + txtTotalTime.Text + ":00";
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalTime"] = varTotalTime;
                }
                else
                {
                    varTotalTime = "";

                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalTime"] = varTotalTime;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalUnits"] = Convert.ToDecimal(txtTotalUnit.Text);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["TotalUnitsOT"] = Convert.ToDecimal(txtTotalUnitOT.Text);

                //OT hrs
                if (txtOThrs.Text != "")
                {
                    varOThrs = Convert.ToDateTime(varDefaultDate.ToShortDateString() + " " + txtOThrs.Text).TimeOfDay;
                    varDateTimeOThrs = varDefaultDate;
                    varDateTimeOThrs = varDateTimeOThrs.AddMinutes(varOThrs.TotalMinutes);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["OTHrs"] = varDateTimeOThrs;
                }
                else
                {
                    varDateTimeOThrs = objLogin_Information.NullDate;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["OTHrs"] = varDateTimeOThrs;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["IsApproveRM"] = Convert.ToBoolean(chkIsApproveByRM.Checked);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["ApproveByRMID"] = Convert.ToInt32((hdfApproveByRMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfApproveByRMID.Value));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["RMCode"] = txtApproveByRM.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["RMDescp"] = txtApproveByRMDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["IsApproveHR"] = Convert.ToBoolean(chkIsApproveByHR.Checked);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["ApproveByHRID"] = Convert.ToInt32((hdfApproveByHRID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfApproveByHRID.Value));
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["HRCode"] = txtApproveByHR.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["HRDescp"] = txtApproveByHRDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["ReasonID"] = Convert.ToInt32(cmbOTReason.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOTReason.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Applicable_For"] = txtApplicable_For.Text;
                //if (chkIsApproveByRM.Checked)
                //{
                //    chkIsApproveByRM.Enabled = false;
                //    btnSave.Enabled = false;
                //    btnDelete.Enabled = false;
                //}
                //else
                //{
                //    chkIsApproveByRM.Enabled = true;
                //    btnSave.Enabled = true;
                //    btnDelete.Enabled = true;
                //}
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["HR_TOTForm_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;

            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }

            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes

                ViewState["OTID"] = 0;
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                cmbOTType.SelectedValue = "0";
                hdfDepartmentID.Value = "";
                txtDepartment.Text = "";
                txtDepartmentCode.Text = "";
                hdfSoftwareSubComponentID.Value = "";
                txtTimeIn.Text = "";
                txtTimeOut.Text = "";
                ViewState["txtTimeOut"] = "";
                ViewState["txtTimeIn"] = "";
                txtTotalTime.Text = "";
                txtTotalUnit.Text = "";
                txtTotalUnitOT.Text = "";
                txtOThrs.Text = "";
                cmbOTType.SelectedValue = "0";
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                dtpStartingDate.SelectedDate = null;
                Session["HR_TOTForm_DataAdapter"] = null;
                ViewState["HR_TOTForm_DataSet"] = null;
                txtCode.Text = "";
                lblCreatedBy.Text = "";
                
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                //chkIsApproveByRM.Visible = false;
                chkIsApproveByRM.Checked = false;
                hdfApproveByHRID.Value = "";
                txtApproveByRM.Text = "";
                txtApproveByRMDescription.Text = "";
                txtApproveByRM.Enabled = false;
                imgbtnApproveByRM.Enabled = false;
                lblSource.Text = "";
                lblIsRejected.Text = "";
                lblRejectedBy.Text = "";
                lblRejectedByDate.Text = "";
                chkIsApproveByHR.Checked = false;
                hdfApproveByRMID.Value = "";
                txtApproveByHR.Text = "";
                txtApproveByHRDescription.Text = "";
                txtApproveByHR.Enabled = false;
                imgbtnApproveByHR.Enabled = false;
                txtExtraHrs.Text = "";
                chkIsFromBulk.Checked = false;
                //if (chkIsApproveByRM.Checked)
                //{
                //    chkIsApproveByRM.Enabled = false;
                //    btnSave.Enabled = false;
                //    btnDelete.Enabled = false;
                //}
                //else
                //{
                //    chkIsApproveByRM.Enabled = true;
                //    btnSave.Enabled = true;
                //    btnDelete.Enabled = true;
                //}
                lblTimeIn.Text = "Time In";
                lblTimeOut.Text = "Time Out";
                cmbOTReason.SelectedValue = "0";
                txtRemark.Text = "";
                txtApplicable_For.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                dtpStartingDate.Enabled = true;
                txtEmployee.Enabled = true;
                cmbOTType.Enabled = true;
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_TOverrTimeForm, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtApproveByRM, txtApproveByRM.ID, imgbtnApproveByRM.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtApproveByHR, txtApproveByHR.ID, imgbtnApproveByHR.ID, "", 0, "");
        }


        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TOverrTimeForm, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["HR_TOTForm_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["OTID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvdtpCode.Enabled = false;
                            lblCode.Font.Bold = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOTReason, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_OTReason, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_HR = null;
                    objLogin_Information = null;
                }
            }
        }

        private bool SavingValidations()
        {
            if (txtTimeIn.Text == "")
            {
                ajxmngr.Alert("Time In cannot be empty.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return false;
            }
            if (txtTimeOut.Text == "")
            {
                ajxmngr.Alert("Time Out cannot be empty.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return false;
            }
            if (txtTotalTime.Text == "")
            {
                ajxmngr.Alert("Total Time cannot be empty.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return false;
            }
            if (chkIsApproveByRM.Checked && txtApproveByRM.Text == "")
            {
                ajxmngr.Alert("Please provide Approve By RM");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByRM);
                return false;
            }
            if (chkIsApproveByHR.Checked && txtApproveByHR.Text == "")
            {
                ajxmngr.Alert("Please provide Approve By HR");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByHR);
                return false;
            }
            if (cmbOTReason.SelectedValue=="16" && txtRemark.Text=="" )  //Reason type Other
            {
                ajxmngr.Alert("Please provide Remark");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                return false;
            }

            objWS_HR = new WS_MetaCube.WS_HR();

            if(cmbOTType.SelectedValue == "1" || cmbOTType.SelectedValue == "2" || cmbOTType.SelectedValue == "4" || cmbOTType.SelectedValue == "5" || cmbOTType.SelectedValue == "6")
            {
                bool varIsAllowanceApplicable = objWS_HR.Check_IsAllowanceApplicableFromPage(Convert.ToInt32(hdfEmployeeID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate));
                if (varIsAllowanceApplicable == true)
                {
                    ajxmngr.Alert("Please delete from Allowance Applicable from page. for date (" + Convert.ToDateTime(dtpStartingDate.SelectedDate).ToString("dd-MM-yyyy") + ")");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    return false;
                }

                bool varIsAllowanceApplicable1 = objWS_HR.Check_IsAllowanceApplicableFromPage(Convert.ToInt32(hdfEmployeeID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate).AddDays(1));
                if (varIsAllowanceApplicable1 == true)
                {
                    ajxmngr.Alert("Please delete from Allowance Applicable from page for date (" + Convert.ToDateTime(dtpStartingDate.SelectedDate).AddDays(1).ToString("dd-MM-yyyy")+")");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    return false;
                }

            }
            else if(cmbOTType.SelectedValue == "3" || cmbOTType.SelectedValue == "7")
            {
                bool varIsAllowanceApplicable = objWS_HR.Check_IsAllowanceApplicableFromPage(Convert.ToInt32(hdfEmployeeID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate));
                if (varIsAllowanceApplicable == true)
                {
                    ajxmngr.Alert("Please delete from Allowance Applicable from page.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    return false;
                }
                
            }
            return true;

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                int varError_Number = 0;
                string varSource = "Labguru";
                string varOTNo = "";
                string varErrorMsg = "";
                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    if (SavingValidations() == true)
                    {
                        DateTime varDateTimeIn, varDateTimeOut, varDateTimeOThrs, varDateTimeExtrahrs;//varDateTimeTotal

                        //TimeSpan varTimeIn = new TimeSpan();
                        //TimeSpan varTimeOut = new TimeSpan();
                        //TimeSpan varTotalTime = new TimeSpan();
                        TimeSpan varOThrs = new TimeSpan();
                        TimeSpan varExtrahrs = new TimeSpan();
                        string varTotalTime = "";
                        //Time In and Time Out
                        //if (cmbOTType.SelectedValue == "3" && varIsNightShift ==false)
                        //{
                        //    varTimeIn = Convert.ToDateTime(dtpStartingDate.SelectedDate.Value.ToShortDateString() + " " + txtTimeIn.Text).TimeOfDay;
                        //    varDateTimeIn = dtpStartingDate.SelectedDate.Value;
                        //    varDateTimeIn = varDateTimeIn.AddMinutes(varTimeIn.TotalMinutes);

                        //    varTimeOut = Convert.ToDateTime(dtpStartingDate.SelectedDate.Value.ToShortDateString() + " " + txtTimeOut.Text).TimeOfDay;
                        //    varDateTimeOut = dtpStartingDate.SelectedDate.Value;
                        //    varDateTimeOut = varDateTimeOut.AddMinutes(varTimeOut.TotalMinutes);
                        //}
                        //else
                        //{
                        varDateTimeIn = Convert.ToDateTime(ViewState["txtTimeIn"].ToString());
                        varDateTimeOut = Convert.ToDateTime(ViewState["txtTimeOut"].ToString());
                        //}

                        DateTime varDefaultDate;
                        varDefaultDate = Convert.ToDateTime("1900-01-01");
                        //Total Time  
                        if (txtTotalTime.Text != "")
                        {
                            //varTotalTime = Convert.ToDateTime(varDefaultDate.ToShortDateString() + " " + txtTotalTime.Text).TimeOfDay;
                            //varDateTimeTotal = varDefaultDate;
                            //varDateTimeTotal = varDateTimeTotal.AddMinutes(varTotalTime.TotalMinutes);
                            varTotalTime = varDefaultDate.ToShortDateString() + " " + txtTotalTime.Text + ":00";

                        }
                        else
                        {
                            varTotalTime = "";
                        }


                        //OT hrs
                        if (txtOThrs.Text != "")
                        {
                            varOThrs = Convert.ToDateTime(varDefaultDate.ToShortDateString() + " " + txtOThrs.Text).TimeOfDay;
                            varDateTimeOThrs = varDefaultDate;
                            varDateTimeOThrs = varDateTimeOThrs.AddMinutes(varOThrs.TotalMinutes);
                        }
                        else
                        {
                            varDateTimeOThrs = objLogin_Information.NullDate;
                        }
                        //Extra hrs
                        if (txtExtraHrs.Text != "")
                        {
                            varExtrahrs = Convert.ToDateTime(varDefaultDate.ToShortDateString() + " " + txtExtraHrs.Text).TimeOfDay;
                            varDateTimeExtrahrs = varDefaultDate;
                            varDateTimeExtrahrs = varDateTimeExtrahrs.AddMinutes(varExtrahrs.TotalMinutes);
                        }
                        else
                        {
                            varDateTimeExtrahrs = objLogin_Information.NullDate;
                        }


                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["HR_TOTForm_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters


                            if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["IsOld"]) == true)
                            {
                                ajxmngr.Alert("Cannot be Edit Old OT Form. Allow only Delete");
                                return;
                            }
                            else
                            {
                                varError_Number = objWS_HR.Update_TOTForm((int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["OTID"],
                                            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                                            Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)),
                                            Convert.ToByte(cmbOTType.SelectedValue), objLogin_Information.LoginUserID,
                                             varDateTimeIn, varDateTimeOut, varTotalTime,
                                            Convert.ToDecimal(txtTotalUnit.Text), Convert.ToDecimal(txtTotalUnitOT.Text), varDateTimeOThrs,
                                            Convert.ToBoolean(chkIsApproveByRM.Checked),
                                            Convert.ToInt32((hdfApproveByRMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfApproveByRMID.Value)),
                                            Convert.ToBoolean(chkIsApproveByHR.Checked),
                                            Convert.ToInt32((hdfApproveByHRID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfApproveByHRID.Value))
                                            , varDateTimeExtrahrs,txtRemark.Text.Trim(), Convert.ToInt32(cmbOTReason.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOTReason.SelectedValue)
                                            , txtApplicable_For.Text
                                        );
                            }
                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    varOTNo = (string)(ViewState["HR_TOTForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["Code"];
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString() + " " + varOTNo;
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_HR.Insert_TOTForm((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TOverrTimeForm, (bool)ViewState["AutomaticNumberingSystem"],
                                Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                                Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)),
                                Convert.ToByte(cmbOTType.SelectedValue),
                                varDateTimeIn, varDateTimeOut, varTotalTime,
                                Convert.ToDecimal(txtTotalUnit.Text), Convert.ToDecimal(txtTotalUnitOT.Text), varDateTimeOThrs,
                                Convert.ToBoolean(chkIsApproveByRM.Checked),
                                Convert.ToInt32((hdfApproveByRMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfApproveByRMID.Value)),
                                Convert.ToBoolean(chkIsApproveByHR.Checked),
                                Convert.ToInt32((hdfApproveByHRID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfApproveByHRID.Value)),
                                varSource, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID
                               , out varOTNo
                               , varDateTimeExtrahrs, txtRemark.Text.Trim(),Convert.ToInt32(cmbOTReason.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbOTReason.SelectedValue)
                              , out varErrorMsg, txtApplicable_For.Text);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString() + " " + varOTNo;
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
                                    if (varErrorMsg != "")
                                    {
                                        ajxmngr.Alert(varErrorMsg);
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                    }
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            GrdValue_Set_DataSet(1);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        }

        private void GrdValue_Set_DataSet(int varSituationID)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_HR.Search_TOTForm((txtCode.Text == "" ? "" : txtCode.Text), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate), Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)), Convert.ToByte(cmbOTType.SelectedValue), varSituationID, out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.Search_TOTForm((txtCode.Text == "" ? "" : txtCode.Text), 
                        Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate), 
                        Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)),
                        Convert.ToByte(cmbOTType.SelectedValue), 1, out Sql_MyDataSet, out SQL_MyDataAdapter
                        , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
                        ,objLogin_Information.LoginOrganizationUnitID);
                }
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["HR_TOTForm_DataSet"] = Sql_MyDataSet;
                    Session["HR_TOTForm_DataAdapter"] = SQL_MyDataAdapter;
                    //chkIsApproveByRM.Visible = true;
                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Operation_Button();
                    Set_Control_Value_From_DataSet();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                objWS_HR = new WS_MetaCube.WS_HR();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();


                try
                {

                    string varMessage = "";
                    varMessage = BL_Common.Form_Common_Method.Check_Hr_tCFOTBalance_Exists(
                        Convert.ToDateTime(dtpStartingDate.SelectedDate),
                        Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                              false);

                    if (varMessage != "")
                    {
                        ajxmngr.Alert(varMessage);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                        return;
                    }
                    Sql_MyDataSet = (DataSet)ViewState["HR_TOTForm_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows.Count;
                    int varDeletedOTID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows[pvarDataSet_RowCounter]["OTID"];

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_HR.Delete_TOTForm(varDeletedOTID, objLogin_Information.LoginUserID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["HR_TOTForm_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Navigate_Button();
                                Set_Control_Value_From_DataSet();

                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            Sql_MyDataSet.RejectChanges();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                }

            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Navigate_Button();
                Set_Control_Value_From_DataSet();


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Navigate_Button();
                Set_Control_Value_From_DataSet();


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_TOTForm_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Navigate_Button();
                    Set_Control_Value_From_DataSet();


                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch(Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_TOTForm_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["HR_TOTForm_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TOTForm].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Operation_Button();
                        Set_Control_Value_From_DataSet();


                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                    }

                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch (Exception)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        //Search_Component 

        //Search_Component 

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
                //Exit
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MLocation);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TOverrTimeForm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(dtpStartingDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtCode.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                GrdValue_Set_DataSet(2);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }

                                    }
                                    break;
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOTType);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtApproveByRM.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfApproveByRMID);
                                            varControlArrayList.Add(txtApproveByRM);
                                            varControlArrayList.Add(txtApproveByRMDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                          

                                            if (hdfApproveByRMID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByRM);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByHR);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtApproveByHR.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfApproveByHRID);
                                            varControlArrayList.Add(txtApproveByHR);
                                            varControlArrayList.Add(txtApproveByHRDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                            if (hdfApproveByHRID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByHR);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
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
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, e.Argument.ToString(), "", true);
        }
        //>>


        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (dtpStartingDate.SelectedDate != null)
            {
                DataRow My_DataRow;


                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                     //1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value)
                     (byte)BL_Common.Common.Enum_SituationID.One, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value), objLogin_Information.LoginOrganizationUnitID
                     , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                    );
                ViewState["ImageButtonClicked"] = false;
                hdfEmployeeID.Value = My_DataRow["ID"].ToString();
                txtEmployee.Text = My_DataRow["Code"].ToString();
                txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
                if (hdfEmployeeID.Value != "")
                {
                    if (cmbOTType.SelectedValue != "0")
                    {
                        SetControlsFromSelectedType(txtEmployee);
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOTType);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                }

            }
            else
            {
                txtEmployee.Text = "";
                ajxmngr.Alert("Please select Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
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

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        DataSet MyDataset = new DataSet();
        static bool varIsNightShift;
        private void SetControlsFromSelectedType(Control cntrl)
        {
            string varMessage;
            MyDataset = new BL_Common.Form_Common_Method().Get_TOT_Validation((Convert.ToDateTime(dtpStartingDate.SelectedDate)), Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)), Convert.ToInt32(cmbOTType.SelectedValue), out varMessage);
            if (varMessage != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cntrl);
                ajxmngr.Alert(varMessage);
                cmbOTType.SelectedValue = "0";
                ClearValidationControls();
                return;
            }
            else
            {
                if (MyDataset == null || MyDataset.Tables[0].Rows.Count == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cntrl);
                    ajxmngr.Alert("No Records Found");
                    return;
                }
                varIsNightShift = Convert.ToBoolean(MyDataset.Tables[0].Rows[0]["IsNightShift"].ToString());

                if ((cmbOTType.SelectedValue == "1" || cmbOTType.SelectedValue == "2" || cmbOTType.SelectedValue == "3" || cmbOTType.SelectedValue == "6") && varIsNightShift == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    ajxmngr.Alert("Night Shift employee cannot be select as a OT type:" + cmbOTType.Text);
                    cmbOTType.SelectedValue = "0";
                    ClearValidationControls();
                    return;
                }

                lblTimeIn.Text = "Time In";
                lblTimeOut.Text = "Time Out";

                if (MyDataset.Tables[0].Rows[0]["Timein"].ToString() == DBNull.Value.ToString())
                {
                    txtTimeIn.Text = "";
                    ViewState["txtTimeIn"] = "";
                }
                else
                {
                    ViewState["txtTimeIn"] = Convert.ToDateTime(MyDataset.Tables[0].Rows[0]["Timein"]).ToString();
                    txtTimeIn.Text = Convert.ToDateTime(MyDataset.Tables[0].Rows[0]["Timein"]).ToString("dd-MM-yyyy hh:mm tt");
                }


                if (MyDataset.Tables[0].Rows[0]["TimeOut"].ToString() == DBNull.Value.ToString())
                {
                    ViewState["txtTimeOut"] = "";
                    txtTimeOut.Text = "";
                }
                else
                {
                    ViewState["txtTimeOut"] = Convert.ToDateTime(MyDataset.Tables[0].Rows[0]["TimeOut"]).ToString();
                     txtTimeOut.Text = Convert.ToDateTime(MyDataset.Tables[0].Rows[0]["TimeOut"]).ToString("dd-MM-yyyy hh:mm tt");
                }
                //}
                if (MyDataset.Tables[0].Rows[0]["TotalTime"].ToString() == DBNull.Value.ToString())
                {
                    txtTotalTime.Text = "";
                }
                else
                {
                    string varTotalTime = MyDataset.Tables[0].Rows[0]["TotalTime"].ToString();
                    string varTime = varTotalTime.Split(' ')[1];

                    txtTotalTime.Text = varTime.Split(':')[0] + ":" + varTime.Split(':')[1];
                }


                txtTotalUnit.Text = MyDataset.Tables[0].Rows[0]["TotalUnits"].ToString() == "" ? "0.00" : Convert.ToString(Math.Round(Convert.ToDecimal(MyDataset.Tables[0].Rows[0]["TotalUnits"].ToString()), 2));
                txtTotalUnitOT.Text = MyDataset.Tables[0].Rows[0]["TotalUnitsOT"].ToString() == "" ? "0.00" : Convert.ToString(Math.Round(Convert.ToDecimal(MyDataset.Tables[0].Rows[0]["TotalUnitsOT"].ToString()), 2));
                txtDepartmentCode.Text = MyDataset.Tables[0].Rows[0]["Code"].ToString();
                txtDepartment.Text = MyDataset.Tables[0].Rows[0]["Description"].ToString();
                hdfDepartmentID.Value = MyDataset.Tables[0].Rows[0]["DepartmentID"].ToString();
                txtApplicable_For.Text = MyDataset.Tables[0].Rows[0]["Applicable_For"].ToString();
                if (MyDataset.Tables[0].Rows[0]["OTHrs"].ToString() == DBNull.Value.ToString())
                {
                    txtOThrs.Text = "";
                }
                else
                {
                    txtOThrs.Text = Convert.ToDateTime(MyDataset.Tables[0].Rows[0]["OTHrs"]).ToString("HH:mm");
                }

                if (MyDataset.Tables[0].Rows[0]["ExtraHrs"].ToString() == DBNull.Value.ToString())
                {
                    txtExtraHrs.Text = "";
                }
                else
                {
                    txtExtraHrs.Text = Convert.ToDateTime(MyDataset.Tables[0].Rows[0]["ExtraHrs"]).ToString("HH:mm");
                    // txtTimeOut.Text = Convert.ToDateTime(MyDataset.Tables[0].Rows[0]["TimeOut"]).ToString("dd/MM/yyyy hh:mm tt");
                }
            }
        }

        protected void cmbOTType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (txtEmployee.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                ajxmngr.Alert("Please provide Employee.");
                return;
            }
            if (cmbOTType != null && cmbOTType.SelectedValue != "0")
            {
                if ((bool)ViewState["ScreenInEditMode"] == false)
                {
                    SetControlsFromSelectedType(cmbOTType);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOTReason);
                }
            }
            else
            {
                ClearValidationControls();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOTType);
            }


        }

        private void ClearValidationControls()
        {
            lblTimeIn.Text = "Time In";
            lblTimeOut.Text = "Time Out";
            hdfDepartmentID.Value = "";
            txtDepartmentCode.Text = "";
            txtDepartment.Text = "";
            txtTimeIn.Text = "";
            txtTimeOut.Text = "";
            txtTotalTime.Text = "";
            txtTotalUnit.Text = "";
            txtTotalUnitOT.Text = "";
            txtOThrs.Text = "";
            txtApplicable_For.Text = "";
            ViewState["txtTimeIn"] = "";
            ViewState["txtTimeOut"] = "";

            chkIsApproveByRM.Checked = false;
            hdfApproveByHRID.Value = "";
            txtApproveByRM.Text = "";
            txtApproveByRMDescription.Text = "";
            txtApproveByRM.Enabled = false;
            imgbtnApproveByRM.Enabled = false;

            chkIsApproveByHR.Checked = false;
            hdfApproveByRMID.Value = "";
            txtApproveByHR.Text = "";
            txtApproveByHRDescription.Text = "";
            txtApproveByHR.Enabled = false;
            imgbtnApproveByHR.Enabled = false;


        }

        protected void dtpStartingDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            if (dtpStartingDate.SelectedDate != null && txtEmployee.Text != "" && cmbOTType.SelectedValue != "0")
            {
                SetControlsFromSelectedType(dtpStartingDate);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByRM);
            }
            if (dtpStartingDate.SelectedDate != null)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        protected void imgbtnApproveByRM_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtApproveByRM_TextChanged(sender, e);
        }

        protected void txtApproveByRM_TextChanged(object sender, EventArgs e)
        {
            //if (txtApproveByRM.Text != "")
            {
                if (chkIsApproveByRM.Checked == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByRM);
                    ajxmngr.Alert("Please tick IsApprove By RM.");
                    return;
                }
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtApproveByRM.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtApproveByRM.ID, out My_DataRow, 1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value));
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtApproveByRM.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtApproveByRM.ID, out My_DataRow);


                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtApproveByRM.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtApproveByRM.ID, out My_DataRow
                               //0, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), 0
                               , (byte)BL_Common.Common.Enum_SituationID.None, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), 0, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                               );

                ViewState["ImageButtonClicked"] = false;
                hdfApproveByRMID.Value = My_DataRow["ID"].ToString();
                txtApproveByRM.Text = My_DataRow["Code"].ToString();
                txtApproveByRMDescription.Text = My_DataRow["Description"].ToString();
                if (txtApproveByRM.Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByHR);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByRM);
                }
            }
        }

        protected void imgbtnApproveByHR_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtApproveByHR_TextChanged(sender, e);
        }

        protected void txtApproveByHR_TextChanged(object sender, EventArgs e)
        {
            //if (txtApproveByHR.Text != "")
            {
                if (chkIsApproveByHR.Checked == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByHR);
                    ajxmngr.Alert("Please tick IsApprove By HR.");
                    return;
                }
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtApproveByHR.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtApproveByHR.ID, out My_DataRow, 1, 0, Convert.ToInt32(hdfDepartmentID.Value == "" ? "0" : hdfDepartmentID.Value));
                // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtApproveByHR.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtApproveByHR.ID, out My_DataRow);

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtApproveByHR.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtApproveByHR.ID, out My_DataRow
    //0, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), 0
    , (byte)BL_Common.Common.Enum_SituationID.Twelve, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), 0, 0
    , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
    );

                ViewState["ImageButtonClicked"] = false;

                hdfApproveByHRID.Value = My_DataRow["ID"].ToString();
                txtApproveByHR.Text = My_DataRow["Code"].ToString();
                txtApproveByHRDescription.Text = My_DataRow["Description"].ToString();
                if (txtApproveByHR.Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByHR);
                }
            }
        }

        protected void chkIsApproveByRM_CheckedChanged(object sender, EventArgs e)
        {
            txtApproveByRM.Text = "";
            txtApproveByRMDescription.Text = "";
            hdfApproveByRMID.Value = "";
            if (chkIsApproveByRM.Checked)
            {
                txtApproveByRM.Enabled = true;
                imgbtnApproveByRM.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByRM);
            }
            else
            {
                txtApproveByRM.Enabled = false;
                imgbtnApproveByRM.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsApproveByHR);
            }
        }

        protected void chkIsApproveByHR_CheckedChanged(object sender, EventArgs e)
        {
            txtApproveByHR.Text = "";
            txtApproveByHRDescription.Text = "";
            hdfApproveByHRID.Value = "";
            if (chkIsApproveByHR.Checked)
            {

                txtApproveByHR.Enabled = true;
                imgbtnApproveByHR.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtApproveByHR);
            }
            else
            {
                txtApproveByHR.Enabled = false;
                imgbtnApproveByHR.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TOverrTimeForm, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginReferenceID, objLogin_Information.LoginOrganizationUnitID, 0, txtCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Two);
            if (My_DataRow["ID"].ToString() != "")
            {
                txtCode.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                GrdValue_Set_DataSet(2);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

            }

        }
    }
}
