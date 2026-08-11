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
    public partial class pg_HR_TLeaveForm : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_TLeaveForm = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        const string pconst_grdLeaveForm_LeaveNo = "LeaveNo";
        const string pconst_grdLeaveForm_EntryDate = "EntryDate";
        const string pconst_grdLeaveForm_Typeofleave = "Typeofleave";
        const string pconst_grdLeaveForm_TypeOfLeaveCode = "TypeOfLeaveCode";
        const string pconst_grdLeaveForm_FromDate = "FromDate";
        const string pconst_grdLeaveForm_ToDate = "ToDate";
        const string pconst_grdLeaveForm_TotalLeave = "TotalLeave";
        const string pconst_grdLeaveForm_Remark = "Remark";
        const string pconst_grdLeaveForm_IsApprove = "IsApprove";
        const string pconst_grdLeaveForm_ApproveBy = "ApproveBy";
        const string pconst_grdLeaveForm_ApproveDate = "ApproveDate";


        const int pconst_grdLeaveForm_ColIndex_LeaveNo = 1;
        const int pconst_grdLeaveForm_ColIndex_EntryDate = 2;
        const int pconst_grdLeaveForm_ColIndex_Typeofleave = 3;
        const int pconst_grdLeaveForm_ColIndex_TypeOfLeaveCode = 4;
        const int pconst_grdLeaveForm_ColIndex_FromDate = 5;
        const int pconst_grdLeaveForm_ColIndex_ToDate = 6;
        const int pconst_grdLeaveForm_ColIndex_TotalLeave = 7;
        const int pconst_grdLeaveForm_ColIndex_Remark = 8;
        const int pconst_grdLeaveForm_ColIndex_IsApprove = 9;
        const int pconst_grdLeaveForm_ColIndex_ApproveBy = 10;
        const int pconst_grdLeaveForm_ColIndex_ApproveDate = 11;
        int pvarDataSet_RowCounter;

        #endregion



        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["HR_TLeaveForm_DataSet"] == null ? null : (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_TTLeaveForm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_TTLeaveForm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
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
                ViewState["LeaveID"] = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["LeaveID"].ToString();
                txtCode.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["Code"].ToString();

                hdfEmployeeID.Value = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtEmployee.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployeeDescription.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["Employee"].ToString();


                txtPhoneNo.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["PhoneNo"].ToString();
                txtEmailID.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["EmailID"].ToString();
                txtRemark.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtTotalLeave.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["TotalLeave"].ToString();

                dtpFromdate.SelectedDate = Convert.ToDateTime((ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["Fromdate"].ToString());
                dtpToDate.SelectedDate = Convert.ToDateTime((ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["ToDate"].ToString());
                dtpReportingType.SelectedDate = Convert.ToDateTime((ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["ReportingDate"].ToString());
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["EntryDate"].ToString());

                cmbTypeOfLeave.SelectedValue = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["TypeOfLeave"].ToString();
                chkIsApprove.Checked = Convert.ToBoolean((ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["IsApprove"].ToString());
                //if (chkIsApprove.Checked)
                //{
                //    chkIsApprove.Enabled = false;
                //    btnSave.Enabled = false;
                //    btnDelete.Enabled = false;
                //}
                //else
                //{
                //    chkIsApprove.Enabled = true;
                //    btnSave.Enabled = true;
                //    btnDelete.Enabled = true;
                //}

                if (Convert.ToInt16(cmbTypeOfLeave.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_TypeOfLeaveID.Paternity))
                {
                    cmbTypeOfLeave.Enabled = false;
                    dtpToDate.Enabled = false;
                    dtpFromdate.Enabled = false;
                }
                else
                {
                    cmbTypeOfLeave.Enabled = true;
                    dtpToDate.Enabled = true;
                    dtpFromdate.Enabled = true;
                }


                // lblCreatedBy.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                lblSource.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["Source"].ToString();
                lblIsRejected.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["IsRejectedRM"].ToString();
                lblRejectedBy.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["RejectBy"].ToString();
                lblRejectedByDate.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["RejectByRMDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows.Count.ToString();
                if (lblSource.Text == "Mobile")
                {
                    lblCreatedBy.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                }
                else
                {
                    lblCreatedBy.Text = (ViewState["HR_TLeaveForm_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                }


                if (hdfEmployeeID.Value != "")
                {
                    Value_SetIn_Grid();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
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
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_TLeaveForm_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["Fromdate"] = dtpFromdate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["ToDate"] = dtpToDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["ReportingDate"] = dtpReportingType.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["TypeOfLeave"] = cmbTypeOfLeave.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["EmailID"] = txtEmailID.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["PhoneNo"] = txtPhoneNo.Text; ;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["TotalLeave"] = txtTotalLeave.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["IsApprove"] = chkIsApprove.Checked;
                //if (chkIsApprove.Checked)
                //{
                //    chkIsApprove.Enabled = false;
                //    btnSave.Enabled = false;
                //    btnDelete.Enabled = false;
                //}
                //else
                //{
                //    chkIsApprove.Enabled = true;
                //    btnSave.Enabled = true;
                //    btnDelete.Enabled = true;
                //}
                //*** Screen wise changes


                Sql_MyDataSet.AcceptChanges();
                ViewState["HR_TLeaveForm_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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

                ViewState["LeaveID"] = 0;
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                cmbTypeOfLeave.SelectedValue = "0";
                txtCode.Text = "";
                hdfSoftwareSubComponentID.Value = "";
                txtRemark.Text = "";
                txtPhoneNo.Text = "";
                txtEmailID.Text = "";
                txtTotalLeave.Text = "";
                dtpEntryDate.SelectedDate = null;
                lblSource.Text = "";
                lblIsRejected.Text = "";
                lblRejectedBy.Text = "";
                lblRejectedByDate.Text = "";
                dtpReportingType.SelectedDate = null;
                dtpFromdate.SelectedDate = null;
                dtpToDate.SelectedDate = null;
                Session["HR_TLeaveForm_DataAdapter"] = null;
                ViewState["HR_TLeaveForm_DataSet"] = null;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                chkIsApprove.Checked = false;
                lnkbtnViewErrorDetails.Visible = false;
                btnImportDate.Visible = false;
                //if (chkIsApprove.Checked)
                //{
                //    chkIsApprove.Enabled = false;
                //    btnSave.Enabled = false;
                //    btnDelete.Enabled = false;
                //}
                //else
                //{
                //    chkIsApprove.Enabled = false;
                //    btnSave.Enabled = true;
                //    btnDelete.Enabled = true;
                //}
                cmbTypeOfLeave.Enabled = true;
                dtpToDate.Enabled = true;
                dtpFromdate.Enabled = true;
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                BL_Common.Grid_Common_Function.Clear_Grid(grdLeaveForm);
                (ViewState["HR_TLeaveForm_Grid_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdLeaveForm.DataSource = ViewState["HR_TLeaveForm_Grid_DataSet"] as DataSet;
                grdLeaveForm.DataBind();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);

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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeave_Application, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");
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
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeave_Application, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["HR_TTLeaveForm_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["LeaveID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["HR_TLeaveForm_Grid_DataSet"] = "";
                    dtpEntryDate.SelectedDate = DateTime.Now.Date;
                    lnkbtnViewErrorDetails.Visible = false;
                    btnImportDate.Visible = false;
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdLeaveForm);
                    ViewState["HR_TLeaveForm_Grid_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdLeaveForm.DataSource = SQL_MyDataSet_Detail_Information;
                    grdLeaveForm.DataBind();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTypeOfLeave, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.HR_Leave_Application_UDT, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.HR_Leave_Application_UDT);
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqftxtCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTypeOfLeave);
                    }


                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    EnableDisableControls(true);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                int varError_Number = 0;
                string varSource = "Labguru";
                string varLeaveNo = "";
                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                    string varMessage = "";

                    varMessage = BL_Common.Form_Common_Method.Check_HR_TLeaveForm_Exists(
                    Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate),
                    Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                      Convert.ToDateTime(dtpReportingType.SelectedDate == null ? objLogin_Information.NullDate : dtpReportingType.SelectedDate),
                       Convert.ToInt32(cmbTypeOfLeave.SelectedValue),
                    Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    chkIsApprove.Checked,
                    0,
                   Convert.ToBoolean(ViewState["ScreenInEditMode"]),false);

                    if (varMessage != "")
                    {

                        ajxmngr.Alert(varMessage);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromdate);
                        return;
                    }

                    //$$$ If Screen is in edit mode then update record
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)ViewState["HR_TLeaveForm_DataSet"];

                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                        //*** Screen wise changes for parameters
                        lnkbtnViewErrorDetails.Visible = false;
                        varError_Number = objWS_HR.Update_TLeaveForm((int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["LeaveID"],
                          Convert.ToByte(cmbTypeOfLeave.SelectedValue), txtEmailID.Text, txtPhoneNo.Text,
                          Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                          Convert.ToDateTime(dtpReportingType.SelectedDate == null ? objLogin_Information.NullDate : dtpReportingType.SelectedDate), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(txtTotalLeave.Text == "" ? "0" : txtTotalLeave.Text), txtRemark.Text, Convert.ToBoolean(chkIsApprove.Checked), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID);
                        Sql_MyDataSet = null;

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            //$$$ If insert into dataset is sucessful
                            if (Update_Into_DataSet() == true)
                            {
                                Set_Control_Value_From_DataSet();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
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
                        varError_Number = objWS_HR.Insert_TLeaveForm((short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeave_Application, (bool)ViewState["AutomaticNumberingSystem"], Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)),
                          Convert.ToByte(cmbTypeOfLeave.SelectedValue), txtEmailID.Text, txtPhoneNo.Text,
                          Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                          Convert.ToDateTime(dtpReportingType.SelectedDate == null ? objLogin_Information.NullDate : dtpReportingType.SelectedDate), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt32(txtTotalLeave.Text == "" ? "0" : txtTotalLeave.Text), txtRemark.Text, varSource,
                          chkIsApprove.Checked, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, out varLeaveNo);

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Clear_Page_Control();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varLeaveNo;
                            //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                    }

                }
                catch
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
                    SearchResult = objWS_HR.Search_TLeaveForm((txtCode.Text == "" ? "" : txtCode.Text), Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)),
                            Convert.ToByte(cmbTypeOfLeave.SelectedValue), Convert.ToString(txtEmailID.Text == "" ? "0" : txtEmailID.Text), (txtPhoneNo.Text == "" ? "0" : txtPhoneNo.Text),
                            Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                            Convert.ToDateTime(dtpReportingType.SelectedDate == null ? objLogin_Information.NullDate : dtpReportingType.SelectedDate), 
                            Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), 
                            Convert.ToInt32(txtTotalLeave.Text == "" ? "0" : txtTotalLeave.Text), 
                            txtRemark.Text, 0, out Sql_MyDataSet, out SQL_MyDataAdapter, 
                            objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID);
                    ViewState["Search_From_TextChange"] = false;

                }

                else
                {
                    SearchResult = objWS_HR.Search_TLeaveForm((txtCode.Text == "" ? "" : txtCode.Text), Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)),
                           Convert.ToByte(cmbTypeOfLeave.SelectedValue), Convert.ToString(txtEmailID.Text == "" ? "0" : txtEmailID.Text), (txtPhoneNo.Text == "" ? "0" : txtPhoneNo.Text),
                           Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                           Convert.ToDateTime(dtpReportingType.SelectedDate == null ? objLogin_Information.NullDate : dtpReportingType.SelectedDate), 
                           Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), 
                           Convert.ToInt32(txtTotalLeave.Text == "" ? "0" : txtTotalLeave.Text), txtRemark.Text, 0, out Sql_MyDataSet, 
                           out SQL_MyDataAdapter, objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID,objLogin_Information.LoginOrganizationUnitID);
                }

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["HR_TLeaveForm_DataSet"] = Sql_MyDataSet;
                    Session["HR_TLeaveForm_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;
                    Set_Operation_Button();
                    Set_Control_Value_From_DataSet();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            string varMessage = "";
            varMessage = BL_Common.Form_Common_Method.Check_HR_TLeaveForm_Exists(
                     Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate),
                     Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                       Convert.ToDateTime(dtpReportingType.SelectedDate == null ? objLogin_Information.NullDate : dtpReportingType.SelectedDate),
                        Convert.ToInt32(cmbTypeOfLeave.SelectedValue),
                     Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                     chkIsApprove.Checked,
                     1, Convert.ToBoolean(ViewState["ScreenInEditMode"]),true);

            if(varMessage != "")
            {
                ajxmngr.Alert(varMessage);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromdate);
                return;
            }

            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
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
                    Sql_MyDataSet = (DataSet)ViewState["HR_TLeaveForm_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows.Count;
                    int varDeletedLeaveID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows[pvarDataSet_RowCounter]["LeaveID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_HR.Delete_TLeaveform(varDeletedLeaveID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["HR_TLeaveForm_DataSet"] = Sql_MyDataSet;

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
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();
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

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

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
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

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
                Sql_MyDataSet = (DataSet)ViewState["HR_TLeaveForm_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_TLeaveForm_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["HR_TLeaveForm_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_TLeaveForm].Rows.Count)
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
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

                }
            }
            catch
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
            objWS_HR = new WS_MetaCube.WS_HR();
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeave_Application:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(dtpEntryDate);
                                            //varControlArrayList.Add(dtpStartingDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtCode.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                //GrdValue_Set_DataSet(2);
                                                btnSearch_Click(null, null);
                                                EnableDisableControls(false);
                                            }
                                            else
                                            {
                                                EnableDisableControls(true);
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
                                                Value_SetIn_Grid();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTypeOfLeave);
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
        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }
        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TLeave_Application, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow, 0, 0, objLogin_Information.LoginReferenceID, 0, 0, txtCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Two);
            if (My_DataRow["ID"].ToString() != "")
            {
                txtCode.Text = My_DataRow["TransactionNumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(null, null);
                EnableDisableControls(false);
            }
            else
            {
                EnableDisableControls(true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

            }
            ViewState["ImageButtonClicked"] = false;
        }

        private void EnableDisableControls(bool isEnable)
        {
            if (isEnable == true)
            {
                txtEmployee.Enabled = true;
                cmbTypeOfLeave.Enabled = true;
                dtpFromdate.Enabled = true;
                dtpToDate.Enabled = true;

            }
            else
            {
                txtEmployee.Enabled = false;
                cmbTypeOfLeave.Enabled = false;
                dtpFromdate.Enabled = false;
                dtpToDate.Enabled = false;
            }
        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
                     (byte)BL_Common.Common.Enum_SituationID.One, 0, 0, objLogin_Information.LoginOrganizationUnitID
                     , objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID//Ou
                                                                                            //1, 0, 0
                );
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployee.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            //btnSearch_Click(null, null);  
            objWS_HR = new WS_MetaCube.WS_HR();
            if (hdfEmployeeID.Value != "")
            {
                Value_SetIn_Grid();
                //else
                //{
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTypeOfLeave);
                //}
            }
            else
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdLeaveForm);
                (ViewState["HR_TLeaveForm_Grid_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdLeaveForm.DataSource = ViewState["HR_TLeaveForm_Grid_DataSet"] as DataSet;
                grdLeaveForm.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
            }
        }


        private void Value_SetIn_Grid()
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();

            //SearchResult = objWS_HR.Search_TLeaveForm((txtCode.Text == "" ? "" : txtCode.Text), Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)),
            //           Convert.ToByte(cmbTypeOfLeave.SelectedValue), Convert.ToString(txtEmailID.Text == "" ? "0" : txtEmailID.Text), (txtPhoneNo.Text == "" ? "0" : txtPhoneNo.Text),
            //           Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
            //           Convert.ToDateTime(dtpReportingType.SelectedDate == null ? objLogin_Information.NullDate : dtpReportingType.SelectedDate), Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToInt32(txtTotalLeave.Text == "" ? "0" : txtTotalLeave.Text), txtRemark.Text, 1, out Sql_MyDataSet, out SQL_MyDataAdapter);


            SearchResult = objWS_HR.Search_TLeaveForm("", Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)),
                       Convert.ToByte(cmbTypeOfLeave.SelectedValue == "" ? "0" : cmbTypeOfLeave.SelectedValue), "", "",
                       objLogin_Information.NullDate, objLogin_Information.NullDate,
                      objLogin_Information.NullDate, objLogin_Information.NullDate, 0, "", 1, out Sql_MyDataSet, out SQL_MyDataAdapter,
                      objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["HR_TLeaveForm_Grid_DataSet"] = Sql_MyDataSet;
                grdLeaveForm.DataSource = Sql_MyDataSet;
                grdLeaveForm.DataBind();
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTypeOfLeave);
            }
        }

        protected void dtpToDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            if (dtpToDate.SelectedDate < dtpFromdate.SelectedDate)
            {
                ajxmngr.Alert("TO Date Should be Greater than or equals From Date.");
                dtpToDate.SelectedDate = null;
                txtTotalLeave.Text = "";

            }
            else
            {
                DateTime varFromDate = Convert.ToDateTime(dtpFromdate.SelectedDate);
                DateTime varToDate = Convert.ToDateTime(dtpToDate.SelectedDate);
                string varTotalLeave = (((varToDate - varFromDate).TotalDays) + 1).ToString();
                txtTotalLeave.Text = varTotalLeave;

            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
        }

        protected void dtpFromdate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            if (dtpFromdate.SelectedDate > dtpToDate.SelectedDate)
            {
                ajxmngr.Alert("From Date Should be Less than To Date.");
                dtpFromdate.SelectedDate = null;
                txtTotalLeave.Text = "";
            }
            if (dtpToDate.SelectedDate != null)
            {
                DateTime varFromDate = Convert.ToDateTime(dtpFromdate.SelectedDate);
                DateTime varToDate = Convert.ToDateTime(dtpToDate.SelectedDate);
                //string varTotalLeave = (varToDate - varFromDate).TotalDays.ToString();
                string varTotalLeave = (((varToDate - varFromDate).TotalDays) + 1).ToString();
                txtTotalLeave.Text = varTotalLeave;

            }

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromdate);

            if (Convert.ToInt16(cmbTypeOfLeave.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_TypeOfLeaveID.Paternity))
            {
                if (hdfEmployeeID.Value != "" && dtpFromdate.SelectedDate != null)
                {
                    DateTime vardate;
                    vardate = BL_Common.Form_Common_Method.get_HolidayCount(Convert.ToDateTime(dtpFromdate.SelectedDate), Convert.ToInt32((hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value)));
                    dtpToDate.SelectedDate = vardate;
                    dtpToDate.Enabled = false;
                    string varTotalLeave = 3.ToString();//Paternity
                    txtTotalLeave.Text = varTotalLeave;
                }
                else
                {
                    ajxmngr.Alert("Please Provide Employee.");
                    dtpFromdate.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                    return;
                }
            }
            else
            {
                dtpToDate.SelectedDate = null;
                dtpToDate.Enabled = true;
            }
        }

        protected void dtpReportingType_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            if (dtpReportingType.SelectedDate <= dtpToDate.SelectedDate)
            {
                ajxmngr.Alert("Reporting Date Should be Greater Than To Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReportingType);
                dtpReportingType.SelectedDate = null;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReportingType);
        }
        protected void grdLeaveForm_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdLeaveForm, e, BL_Common.Common.Enum_SoftwareComponent.HR);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdLeaveForm);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdLeaveForm_LeaveNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_LeaveNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLeaveForm_EntryDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_EntryDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLeaveForm_Typeofleave].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_Typeofleave].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLeaveForm_FromDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_FromDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLeaveForm_ToDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_ToDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLeaveForm_TotalLeave].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_TotalLeave].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLeaveForm_Remark].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_Remark].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLeaveForm_IsApprove].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_IsApprove].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLeaveForm_TypeOfLeaveCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_TypeOfLeaveCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLeaveForm_ApproveBy].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_ApproveBy].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdLeaveForm_ApproveDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLeaveForm_ApproveDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdLeaveForm, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdLeaveForm_Date].Controls[0] as RadDatePicker), (item[pconst_grdLeaveForm_Remark].Controls[0] as TextBox));

            }
        }

        protected void txtEmailID_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (BL_Common.Form_Common_Method.Email_Validation_API(txtEmailID.Text.Trim(), objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
                ajxmngr.Alert("Please Enter Valid Email ID : " + txtEmailID.Text);
                txtEmailID.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhoneNo);
            }
        }
        protected void btnAttached_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet ds_result = new DataSet();
            //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            //{
            //    ajxmngr.Alert("Cannot be upload file in screen edit mode");
            //    return;
            //}

            if (fuBtnUpload.HasFile == true)
            {
                string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                {
                    string strFileName = fuBtnUpload.FileName;
                    string strFileType = varFileExt;
                    string strNewPath = string.Empty;

                    if (varFileExt.ToLower() == ".xls")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "LeaveApplication")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xlsx")
                    {
                        if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "LeaveApplication")
                        {
                            ajxmngr.Alert("File name is not same as dowloaded file name.");
                            return;
                        }
                    }

                    if (varFileExt.ToLower() == ".xls")
                    {
                        strFileType = ".xls";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else if (varFileExt.ToLower() == ".xlsx")
                    {
                        strFileType = ".xlsx";
                        strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    else
                    {
                        fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                        strNewPath = Server.MapPath("~/Import/" + strFileName);
                    }
                    ViewState["strFileType"] = strFileType;
                    ViewState["strNewPath"] = strNewPath;

                    //ds_result = objWS_HR.HR_TEmployeeAdvance_Import_Information(
                    //            (ViewState["strFileType"].ToString()), ViewState["strNewPath"].ToString(),
                    //             Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee),
                    //              Convert.ToInt32(BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Advance)
                    //           );
                    ds_result = new BL_Common.Form_Common_Method().HR_TLeaveForm(ViewState["strFileType"].ToString(), ViewState["strNewPath"].ToString(), 
                        objLogin_Information.LoginUserID,objLogin_Information.LoginCompanyID,objLogin_Information.LoginOrganizationUnitID);

                    if (ds_result != null && ds_result.Tables[0].Rows.Count > 0)
                    {
                        if (ds_result == null || ds_result.Tables[1].Rows.Count == 0)
                        {
                            ViewState["HR_TLeaveForm_Grid_DataSet"] = ds_result;
                            ViewState["HR_TLeaveForm_Grid_DataSet_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdLeaveForm);
                            grdLeaveForm.DataSource = (DataSet)ViewState["HR_TLeaveForm_Grid_DataSet"];
                            grdLeaveForm.DataBind();

                            ViewState["HR_TLeaveForm_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            btnImportDate.Visible = true;
                            btnSave.Enabled = false;
                        }
                        else
                        {
                            ds_result.Tables[0].Rows.Clear();
                            ViewState["HR_TLeaveForm_Grid_DataSet"] = ds_result;
                            ViewState["HR_TLeaveForm_Grid_DataSet_Original"] = ds_result.Copy();
                            BL_Common.Grid_Common_Function.Clear_Grid(grdLeaveForm);
                            grdLeaveForm.DataSource = (DataSet)ViewState["HR_TLeaveForm_Grid_DataSet"];
                            grdLeaveForm.DataBind();

                            ViewState["HR_TLeaveForm_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                    }
                    else
                    {
                        ds_result.Tables[0].Rows.Clear();
                        ViewState["HR_TLeaveForm_Grid_DataSet"] = ds_result;
                        ViewState["HR_TLeaveForm_Grid_DataSet_Original"] = ds_result.Copy();
                        BL_Common.Grid_Common_Function.Clear_Grid(grdLeaveForm);
                        grdLeaveForm.DataSource = (DataSet)ViewState["HR_TLeaveForm_Grid_DataSet"];
                        grdLeaveForm.DataBind();

                        if (ds_result == null || ds_result.Tables[1].Rows.Count > 0)
                        {
                            ViewState["HR_TLeaveForm_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = true;
                            ajxmngr.Alert("Incorrect data found in file.");
                        }
                        else
                        {
                            ds_result.Tables[1].Rows.Clear();
                            ViewState["HR_TLeaveForm_UploadErrorDetails"] = ds_result.Tables[1];
                            lnkbtnViewErrorDetails.Visible = false;
                            btnImportDate.Visible = true;
                            btnSave.Enabled = false;
                            ajxmngr.Alert("No Records Found.");
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert("File type should be .xls or .xslx");
                }
            }
            else
            {
                ajxmngr.Alert("File not found");
            }
        }

        protected void lnkbtnViewErrorDetails_Click(object sender, EventArgs e)
        {
            grdUploadErrorDetails.DataSource = (DataTable)ViewState["HR_TLeaveForm_UploadErrorDetails"];
            grdUploadErrorDetails.DataBind();
            tltpImportErrorDetails.Show();
        }

        protected void btnImportDate_Click(object sender, EventArgs e)
        {
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (grdLeaveForm.Items.Count == 0)
            {
                ajxmngr.Alert("Nothing to save ...");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLeaveForm);
                return;
            }
            try
            {
                varError_Number = new BL_Common.Form_Common_Method().Insert_HR_TLeaveForm(
                                (ViewState["HR_TLeaveForm_Grid_DataSet"] as DataSet), Convert.ToString(((DataSet)ViewState["HR_TLeaveForm_Grid_DataSet"]).DataSetName),
                                Convert.ToString(((DataSet)ViewState["HR_TLeaveForm_Grid_DataSet"]).Tables[0].TableName), objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"]);

                if (varError_Number == 0)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdLeaveForm);
                    (ViewState["HR_TLeaveForm_Grid_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    grdLeaveForm.DataSource = ViewState["HR_TLeaveForm_Grid_DataSet"] as DataSet;
                    grdLeaveForm.DataBind();
                    ajxmngr.Alert("Record(s) Import Successfully.");
                }
                else
                {
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                }
            }
            catch (Exception a)
            {
                ajxmngr.Alert(a.Message);
            }
        }

        protected void cmbTypeOfLeave_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Convert.ToInt16(cmbTypeOfLeave.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_TypeOfLeaveID.Paternity))
            {
                dtpToDate.Enabled = false;
            }
            else
            {
                dtpToDate.Enabled = true;
            }
        }
    }
}
