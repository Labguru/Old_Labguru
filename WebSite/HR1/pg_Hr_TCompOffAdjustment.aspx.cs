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

namespace DentaSoft.HR
{
    public partial class pg_Hr_TCompOffAdjustment : System.Web.UI.Page
    {

        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;
        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["pg_Hr_TCompOffAdjustment"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["pg_Hr_TCompOffAdjustment"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }


        private void Clear_Page_Control()
        {
            try
            {
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                dtpStartingDate.SelectedDate = null;

                DtpInTimeValue.SelectedDate = null;
                DtpOutTimeValue.SelectedDate = null;
                DtpTotalTimeValue.SelectedDate = null;
                ViewState["CompOffAdjustmentID"] = 0;
                ViewState["Transactionnumber"] = "";

                chkIsCompOffAdjustment.Checked = false;
                chkIsCompOffAdjustment_CheckedChanged(null, null);
                dpCompOffAdjustment.SelectedDate = null;

                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["ScreenInEditMode"] = false;
                hdfSoftwareSubComponentID.Value = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Hr_TCompOffAdjustment)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Hr_TCompOffAdjustment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["pg_Hr_TCompOffAdjustment"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["CompOffAdjustmentID"] = 0;
                    ViewState["Transactionnumber"] = "";
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    btnDelete.Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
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

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployee, txtEmployee.ID, imgbtnEmployee.ID, "", 0, "");
        }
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
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(bool varbtn)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varbtn)
                {
                    if (dtpStartingDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Please Provide Date");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value)) == 0)
                    {
                        ajxmngr.Alert("Please Provide Employee");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (chkIsCompOffAdjustment.Checked)
                    {
                        if (dpCompOffAdjustment.SelectedDate == null)
                        {
                            ajxmngr.Alert("Please Provide Comp Off Adjustment Date");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dpCompOffAdjustment);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    objWS_HR = new WS_MetaCube.WS_HR();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varID = 0;
                    WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
                    objWS_HR = new WS_MetaCube.WS_HR();
                    DataSet Sql_MyDataSet = new DataSet();
                    try
                    {
                        string varErrorMsg = "";
                        varErrorMsg = new BL_Common.Form_Common_Method().Get_Check_Employee_CompOff_Details(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 1,
                            dpCompOffAdjustment.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dpCompOffAdjustment.SelectedDate));

                        if (varErrorMsg != "")
                        {
                            ajxmngr.Alert(varErrorMsg);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                            return;
                        }

                        string Transactionnumber = "";
                        int CompOffAdjustmentID = 0;

                        varID = objWS_HR.Save_CompOffAdjustment_Information(objLogin_Information.LoginUserID, Convert.ToInt32(hdfEmployeeID.Value == "" ? "0" : hdfEmployeeID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate).Date,
                                                chkIsCompOffAdjustment.Checked, "",
                                                Convert.ToDateTime(dpCompOffAdjustment.SelectedDate == null ? objLogin_Information.NullDate : dpCompOffAdjustment.SelectedDate).Date,
                                                Convert.ToDateTime(DtpInTimeValue.SelectedDate == null ? objLogin_Information.NullDate : DtpInTimeValue.SelectedDate),
                                                Convert.ToDateTime(DtpOutTimeValue.SelectedDate == null ? objLogin_Information.NullDate : DtpOutTimeValue.SelectedDate),
                                                Convert.ToDateTime(DtpTotalTimeValue.SelectedDate == null ? objLogin_Information.NullDate : DtpTotalTimeValue.SelectedDate), out Transactionnumber, out CompOffAdjustmentID,
                                                Convert.ToInt32(ViewState["CompOffAdjustmentID"]), ViewState["Transactionnumber"].ToString());
                        if (varID == 0)
                        {
                            if (Transactionnumber != "")
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString() + " CompOff Number :" + Transactionnumber;
                            }
                            else
                            {
                                lblMessage.Text = "Record Updated Successfully";
                            }
                            string CompOff_Details = "";
                            if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
                            {
                                CompOff_Details = new BL_Common.Form_Common_Method().Get_Check_Employee_CompOff_Details(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 1,
                                    dpCompOffAdjustment.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dpCompOffAdjustment.SelectedDate));
                                if (CompOff_Details != "")
                                {
                                    {
                                        ajxmngr.Alert(CompOff_Details);
                                        hdfEmployeeID.Value = "";
                                        txtEmployee.Text = "";
                                        txtEmployeeDescription.Text = "";
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                        return;
                                    }
                                }

                                DataSet getData = null;
                                getData = objWS_HR.Search_HR_TCompOffAdjustment(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value));

                                if (getData != null && getData.Tables[0].Rows.Count != 0)
                                {
                                    DtpInTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TimeIn"].ToString());
                                    DtpOutTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TimeOut"].ToString());
                                    DtpTotalTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TotalTime"].ToString());
                                    ViewState["CompOffAdjustmentID"] = Convert.ToInt32(getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString());
                                    ViewState["Transactionnumber"] = getData.Tables[0].Rows[0]["Transactionnumber"].ToString();

                                    if (Convert.ToInt32(getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString() == "" ? "0" : getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString()) != 0)
                                    {
                                        chkIsCompOffAdjustment.Checked = Convert.ToBoolean(getData.Tables[0].Rows[0]["IsCompOffAdjustment"].ToString());
                                        chkIsCompOffAdjustment.Enabled = true;
                                        btnDelete.Enabled = true;
                                        chkIsCompOffAdjustment_CheckedChanged(null, null);
                                        if (Convert.ToDateTime(getData.Tables[0].Rows[0]["CompOffAdjustmentDate"].ToString()) == Convert.ToDateTime("01/1/1900 00:00:00"))
                                        {
                                            dpCompOffAdjustment.SelectedDate = null;
                                        }
                                        else
                                        {
                                            dpCompOffAdjustment.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["CompOffAdjustmentDate"].ToString());
                                        }

                                        if (Convert.ToInt32(ViewState["CompOffAdjustmentID"].ToString() == "" ? "0" : ViewState["CompOffAdjustmentID"].ToString()) != 0 && chkIsCompOffAdjustment.Checked)
                                        {
                                            chkIsCompOffAdjustment.Enabled = false;
                                            dpCompOffAdjustment.Enabled = false;
                                        }

                                        lblCreatedBy.Text = (getData.Tables[0].Rows[0]["Createdby"].ToString());
                                        lblCreationDate.Text = (getData.Tables[0].Rows[0]["CreationDate"].ToString());
                                        lblModifyBy.Text = (getData.Tables[0].Rows[0]["ModifyBy"].ToString());
                                        lblModificationDate.Text = (getData.Tables[0].Rows[0]["ModificationDate"].ToString());
                                    }
                                    else
                                    {
                                        chkIsCompOffAdjustment.Checked = false;
                                        btnDelete.Enabled = false;
                                        chkIsCompOffAdjustment_CheckedChanged(null, null);
                                        dpCompOffAdjustment.SelectedDate = null;
                                    }
                                }
                                else
                                {
                                    DtpInTimeValue.SelectedDate = null;
                                    DtpOutTimeValue.SelectedDate = null;
                                    DtpTotalTimeValue.SelectedDate = null;

                                    chkIsCompOffAdjustment.Checked = false;

                                    if (chkIsCompOffAdjustment.Checked)
                                    {
                                        dpCompOffAdjustment.Enabled = true;
                                        lblCompOffAdjustmentDate.Font.Bold = true;
                                    }
                                    else
                                    {
                                        dpCompOffAdjustment.Enabled = false;
                                        lblCompOffAdjustmentDate.Font.Bold = false;
                                    }
                                    dpCompOffAdjustment.SelectedDate = null;

                                    lblCreatedBy.Text = "";
                                    lblCreationDate.Text = "";
                                    lblModifyBy.Text = "";
                                    lblModificationDate.Text = "";
                                }
                            }

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
                        }
                        else
                        {
                            ajxmngr.Alert("Failed !");
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                    //$$$ If Screen is in edit mode then update record
                }
            }
        }
        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployee_TextChanged(sender, e);
        }

        protected void txtEmployee_TextChanged(object sender, EventArgs e)
        {
            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
            objWS_HR = new WS_MetaCube.WS_HR();

            if (dtpStartingDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Date.");
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }

            if (dtpStartingDate.SelectedDate != null)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployee.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployee.ID, out My_DataRow,
               (byte)BL_Common.Common.Enum_SituationID.Ten, 0, 0, objLogin_Information.LoginOrganizationUnitID,objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
               );

                hdfEmployeeID.Value = My_DataRow["ID"].ToString();
                txtEmployee.Text = My_DataRow["Code"].ToString();
                txtEmployeeDescription.Text = My_DataRow["Description"].ToString();

                string CompOff_Details;
                if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "" && dtpStartingDate.SelectedDate != null)
                {
                    CompOff_Details = new BL_Common.Form_Common_Method().Get_Check_Employee_CompOff_Details(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 1,
                        dpCompOffAdjustment.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dpCompOffAdjustment.SelectedDate));
                    if (CompOff_Details != "")
                    {
                        {
                            ajxmngr.Alert(CompOff_Details);
                            hdfEmployeeID.Value = "";
                            txtEmployee.Text = "";
                            txtEmployeeDescription.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                            return;
                        }
                    }

                    DataSet getData = null;
                    getData = objWS_HR.Search_HR_TCompOffAdjustment(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value));

                    if (getData != null && getData.Tables[0].Rows.Count != 0)
                    {
                        DtpInTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TimeIn"].ToString());
                        DtpOutTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TimeOut"].ToString());
                        DtpTotalTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TotalTime"].ToString());
                        ViewState["CompOffAdjustmentID"] = Convert.ToInt32(getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString());
                        ViewState["Transactionnumber"] = getData.Tables[0].Rows[0]["Transactionnumber"].ToString();

                        if (Convert.ToInt32(getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString() == "" ? "0" : getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString()) != 0)
                        {
                            chkIsCompOffAdjustment.Checked = Convert.ToBoolean(getData.Tables[0].Rows[0]["IsCompOffAdjustment"].ToString());
                            chkIsCompOffAdjustment.Enabled = true;
                            btnDelete.Enabled = true;
                            chkIsCompOffAdjustment_CheckedChanged(null, null);
                            if (Convert.ToDateTime(getData.Tables[0].Rows[0]["CompOffAdjustmentDate"].ToString()) == Convert.ToDateTime("01/1/1900 00:00:00"))
                            {
                                dpCompOffAdjustment.SelectedDate = null;
                            }
                            else
                            {
                                dpCompOffAdjustment.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["CompOffAdjustmentDate"].ToString());
                            }

                            if (Convert.ToInt32(ViewState["CompOffAdjustmentID"].ToString() == "" ? "0" : ViewState["CompOffAdjustmentID"].ToString()) != 0 && chkIsCompOffAdjustment.Checked)
                            {
                                chkIsCompOffAdjustment.Enabled = false;
                                dpCompOffAdjustment.Enabled = false;
                            }
                            lblCreatedBy.Text = (getData.Tables[0].Rows[0]["Createdby"].ToString());
                            lblCreationDate.Text = (getData.Tables[0].Rows[0]["CreationDate"].ToString());
                            lblModifyBy.Text = (getData.Tables[0].Rows[0]["ModifyBy"].ToString());
                            lblModificationDate.Text = (getData.Tables[0].Rows[0]["ModificationDate"].ToString());
                        }
                        else
                        {
                            chkIsCompOffAdjustment.Checked = false;
                            chkIsCompOffAdjustment.Enabled = false;
                            btnDelete.Enabled = false;
                            chkIsCompOffAdjustment_CheckedChanged(null, null);
                            dpCompOffAdjustment.SelectedDate = null;
                        }
                    }
                    else
                    {
                        DtpInTimeValue.SelectedDate = null;
                        DtpOutTimeValue.SelectedDate = null;
                        DtpTotalTimeValue.SelectedDate = null;

                        chkIsCompOffAdjustment.Checked = false;

                        if (chkIsCompOffAdjustment.Checked)
                        {
                            dpCompOffAdjustment.Enabled = true;
                            lblCompOffAdjustmentDate.Font.Bold = true;
                        }
                        else
                        {
                            dpCompOffAdjustment.Enabled = false;
                            lblCompOffAdjustmentDate.Font.Bold = false;
                        }
                        dpCompOffAdjustment.SelectedDate = null;

                        lblCreatedBy.Text = "";
                        lblCreationDate.Text = "";
                        lblModifyBy.Text = "";
                        lblModificationDate.Text = "";
                    }
                }
                else
                {

                    hdfEmployeeID.Value = "";
                    txtEmployee.Text = "";
                    txtEmployeeDescription.Text = "";
                    DtpInTimeValue.SelectedDate = null;
                    DtpOutTimeValue.SelectedDate = null;
                    DtpTotalTimeValue.SelectedDate = null;

                    chkIsCompOffAdjustment.Checked = false;

                    if (chkIsCompOffAdjustment.Checked)
                    {
                        dpCompOffAdjustment.Enabled = true;
                        lblCompOffAdjustmentDate.Font.Bold = true;
                    }
                    else
                    {
                        dpCompOffAdjustment.Enabled = false;
                        lblCompOffAdjustmentDate.Font.Bold = false;
                    }
                    dpCompOffAdjustment.SelectedDate = null;
                    chkIsCompOffAdjustment.Enabled = false;
                    lblMessage.Text = "";
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                hdfEmployeeID.Value = "";
                txtEmployee.Text = "";
                txtEmployeeDescription.Text = "";
                ajxmngr.Alert("Please select Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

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
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {

                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Hr_TCompOffAdjustment);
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

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value != "0" && hdfEmployeeID.Value != "")
                                                {
                                                    string CompOff_Details;

                                                    CompOff_Details = new BL_Common.Form_Common_Method().Get_Check_Employee_CompOff_Details(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 1,
                                                        dpCompOffAdjustment.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dpCompOffAdjustment.SelectedDate));
                                                    if (CompOff_Details != "")
                                                    {
                                                        {
                                                            ajxmngr.Alert(CompOff_Details);
                                                            hdfEmployeeID.Value = "";
                                                            txtEmployee.Text = "";
                                                            txtEmployeeDescription.Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployee);
                                                            return;
                                                        }
                                                    }


                                                    DataSet getData = null;
                                                    getData = objWS_HR.Search_HR_TCompOffAdjustment(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value));

                                                    if (getData != null && getData.Tables[0].Rows.Count != 0)
                                                    {
                                                        DtpInTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TimeIn"].ToString());
                                                        DtpOutTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TimeOut"].ToString());
                                                        DtpTotalTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TotalTime"].ToString());
                                                        ViewState["CompOffAdjustmentID"] = Convert.ToInt32(getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString());
                                                        ViewState["Transactionnumber"] = (getData.Tables[0].Rows[0]["Transactionnumber"].ToString());

                                                        if (Convert.ToInt32(getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString() == "" ? "0" : getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString()) != 0)
                                                        {
                                                            chkIsCompOffAdjustment.Checked = Convert.ToBoolean(getData.Tables[0].Rows[0]["IsCompOffAdjustment"].ToString());
                                                            chkIsCompOffAdjustment.Enabled = true;
                                                            btnDelete.Enabled = true;
                                                            chkIsCompOffAdjustment_CheckedChanged(null, null);
                                                            if (Convert.ToDateTime(getData.Tables[0].Rows[0]["CompOffAdjustmentDate"].ToString()) == Convert.ToDateTime("01/1/1900 00:00:00"))
                                                            {
                                                                dpCompOffAdjustment.SelectedDate = null;
                                                            }
                                                            else
                                                            {
                                                                dpCompOffAdjustment.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["CompOffAdjustmentDate"].ToString());
                                                            }

                                                            if (Convert.ToInt32(ViewState["CompOffAdjustmentID"].ToString() == "" ? "0" : ViewState["CompOffAdjustmentID"].ToString()) != 0 && chkIsCompOffAdjustment.Checked)
                                                            {
                                                                chkIsCompOffAdjustment.Enabled = false;
                                                                dpCompOffAdjustment.Enabled = false;
                                                            }

                                                            lblCreatedBy.Text = (getData.Tables[0].Rows[0]["Createdby"].ToString());
                                                            lblCreationDate.Text = (getData.Tables[0].Rows[0]["CreationDate"].ToString());
                                                            lblModifyBy.Text = (getData.Tables[0].Rows[0]["ModifyBy"].ToString());
                                                            lblModificationDate.Text = (getData.Tables[0].Rows[0]["ModificationDate"].ToString());
                                                        }
                                                        else
                                                        {
                                                            chkIsCompOffAdjustment.Checked = false;
                                                            chkIsCompOffAdjustment.Enabled = false;
                                                            btnDelete.Enabled = false;
                                                            chkIsCompOffAdjustment_CheckedChanged(null, null);
                                                            dpCompOffAdjustment.SelectedDate = null;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        DtpInTimeValue.SelectedDate = null;
                                                        DtpOutTimeValue.SelectedDate = null;
                                                        DtpTotalTimeValue.SelectedDate = null;

                                                        chkIsCompOffAdjustment.Checked = false;

                                                        if (chkIsCompOffAdjustment.Checked)
                                                        {
                                                            dpCompOffAdjustment.Enabled = true;
                                                            lblCompOffAdjustmentDate.Font.Bold = true;
                                                        }
                                                        else
                                                        {
                                                            dpCompOffAdjustment.Enabled = false;
                                                            lblCompOffAdjustmentDate.Font.Bold = false;
                                                        }

                                                        dpCompOffAdjustment.SelectedDate = null;

                                                        lblCreatedBy.Text = "";
                                                        lblCreationDate.Text = "";
                                                        lblModifyBy.Text = "";
                                                        lblModificationDate.Text = "";
                                                    }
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
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdEditAttendance_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdEditAttendance_Row"];
            }
        }

        protected void dtpStartingDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            WS_MetaCube.WS_HR objWS_HR = new WS_MetaCube.WS_HR();
            objWS_HR = new WS_MetaCube.WS_HR();

            if (dtpStartingDate.SelectedDate != null && Convert.ToDateTime(dtpStartingDate.SelectedDate).Date > objLogin_Information.ServerDate.Date)
            {
                dtpStartingDate.SelectedDate = null;
                ajxmngr.Alert("Date Cannot be greater than Server Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                return;
            }
            if ((hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value)) != 0)
            {
                string CompOff_Details;
                CompOff_Details = new BL_Common.Form_Common_Method().Get_Check_Employee_CompOff_Details(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 1,
                    dpCompOffAdjustment.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dpCompOffAdjustment.SelectedDate));
                if (CompOff_Details != "")
                {
                    ajxmngr.Alert(CompOff_Details);
                    dtpStartingDate.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);

                    DtpInTimeValue.SelectedDate = null;
                    DtpOutTimeValue.SelectedDate = null;
                    DtpTotalTimeValue.SelectedDate = null;

                    chkIsCompOffAdjustment.Checked = false;

                    if (chkIsCompOffAdjustment.Checked)
                    {
                        dpCompOffAdjustment.Enabled = true;
                        lblCompOffAdjustmentDate.Font.Bold = true;
                    }
                    else
                    {
                        dpCompOffAdjustment.Enabled = false;
                        lblCompOffAdjustmentDate.Font.Bold = false;
                    }
                    dpCompOffAdjustment.SelectedDate = null;

                    lblCreatedBy.Text = "";
                    lblCreationDate.Text = "";
                    lblModifyBy.Text = "";
                    lblModificationDate.Text = "";
                    return;
                }


                DataSet getData = null;
                getData = objWS_HR.Search_HR_TCompOffAdjustment(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value));

                if (getData != null && getData.Tables[0].Rows.Count != 0)
                {
                    DtpInTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TimeIn"].ToString());
                    DtpOutTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TimeOut"].ToString());
                    DtpTotalTimeValue.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["TotalTime"].ToString());
                    ViewState["CompOffAdjustmentID"] = Convert.ToInt32(getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString());
                    ViewState["Transactionnumber"] = getData.Tables[0].Rows[0]["Transactionnumber"].ToString();

                    if (Convert.ToInt32(getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString() == "" ? "0" : getData.Tables[0].Rows[0]["CompOffAdjustmentID"].ToString()) != 0)
                    {
                        chkIsCompOffAdjustment.Checked = Convert.ToBoolean(getData.Tables[0].Rows[0]["IsCompOffAdjustment"].ToString());
                        chkIsCompOffAdjustment.Enabled = true;
                        btnDelete.Enabled = true;
                        chkIsCompOffAdjustment_CheckedChanged(null, null);
                        if (Convert.ToDateTime(getData.Tables[0].Rows[0]["CompOffAdjustmentDate"].ToString()) == Convert.ToDateTime("01/1/1900 00:00:00"))
                        {
                            dpCompOffAdjustment.SelectedDate = null;
                        }
                        else
                        {
                            dpCompOffAdjustment.SelectedDate = Convert.ToDateTime(getData.Tables[0].Rows[0]["CompOffAdjustmentDate"].ToString());
                        }

                        if (Convert.ToInt32(ViewState["CompOffAdjustmentID"].ToString() == "" ? "0" : ViewState["CompOffAdjustmentID"].ToString()) != 0 && chkIsCompOffAdjustment.Checked)
                        {
                            chkIsCompOffAdjustment.Enabled = false;
                            dpCompOffAdjustment.Enabled = false;
                        }
                        lblCreatedBy.Text = (getData.Tables[0].Rows[0]["Createdby"].ToString());
                        lblCreationDate.Text = (getData.Tables[0].Rows[0]["CreationDate"].ToString());
                        lblModifyBy.Text = (getData.Tables[0].Rows[0]["ModifyBy"].ToString());
                        lblModificationDate.Text = (getData.Tables[0].Rows[0]["ModificationDate"].ToString());

                    }
                    else
                    {
                        chkIsCompOffAdjustment.Checked = false;
                        chkIsCompOffAdjustment.Enabled = false;
                        btnDelete.Enabled = false;
                        chkIsCompOffAdjustment_CheckedChanged(null, null);
                        dpCompOffAdjustment.SelectedDate = null;
                    }
                }
                else
                {
                    DtpInTimeValue.SelectedDate = null;
                    DtpOutTimeValue.SelectedDate = null;
                    DtpTotalTimeValue.SelectedDate = null;

                    chkIsCompOffAdjustment.Checked = false;

                    if (chkIsCompOffAdjustment.Checked)
                    {
                        dpCompOffAdjustment.Enabled = true;
                        lblCompOffAdjustmentDate.Font.Bold = true;
                    }
                    else
                    {
                        dpCompOffAdjustment.Enabled = false;
                        lblCompOffAdjustmentDate.Font.Bold = false;
                    }
                    dpCompOffAdjustment.SelectedDate = null;

                    lblCreatedBy.Text = "";
                    lblCreationDate.Text = "";
                    lblModifyBy.Text = "";
                    lblModificationDate.Text = "";
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        protected void dpCompOffAdjustment_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (dpCompOffAdjustment.SelectedDate != null && Convert.ToDateTime(dpCompOffAdjustment.SelectedDate).Date > objLogin_Information.ServerDate.Date)
            {
                dpCompOffAdjustment.SelectedDate = null;
                ajxmngr.Alert("Date Cannot be greater than Server Date.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dpCompOffAdjustment);
                return;
            }

            string CompOff_Details = "";
            if (dpCompOffAdjustment.SelectedDate != null)
            {
                CompOff_Details = new BL_Common.Form_Common_Method().Get_Check_Employee_CompOff_Details(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 2,
                    dpCompOffAdjustment.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dpCompOffAdjustment.SelectedDate));

                if (CompOff_Details != "")
                {
                    ajxmngr.Alert(CompOff_Details);
                    dpCompOffAdjustment.SelectedDate = null;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dpCompOffAdjustment);
                    return;
                }
            }
        }

        protected void chkIsCompOffAdjustment_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsCompOffAdjustment.Checked)
            {
                dpCompOffAdjustment.Enabled = true;
                lblCompOffAdjustmentDate.Font.Bold = true;
            }
            else
            {
                dpCompOffAdjustment.Enabled = false;
                lblCompOffAdjustmentDate.Font.Bold = false;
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
                ViewState["Delete_Confirmation"] = false;
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                int varError_Number = 0;
                try
                {
                    string CompOff_Details = "";

                    CompOff_Details = new BL_Common.Form_Common_Method().Get_Check_Employee_CompOff_Details(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpStartingDate.SelectedDate), hdfEmployeeID.Value == "" ? 0 : Convert.ToInt32(hdfEmployeeID.Value), 3,
                        dpCompOffAdjustment.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dpCompOffAdjustment.SelectedDate));
                    if (CompOff_Details != "")
                    {
                        {
                            ajxmngr.Alert(CompOff_Details);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                            return;
                        }
                    }

                    int varCompOffAdjustmentID = Convert.ToInt32(ViewState["CompOffAdjustmentID"].ToString() == "" ? "0" : ViewState["CompOffAdjustmentID"]);
                    string varTransactionnumber = ViewState["Transactionnumber"].ToString();

                    //$$$ If delete from dataset is successful                    
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_HR.Delete_TCompOffAdjustment(varCompOffAdjustmentID, varTransactionnumber);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            //$$$ If only one record was present and that was deleted suceessfully.
                            {
                                Clear_Page_Control();
                                chkIsCompOffAdjustment.Enabled = false;
                                Set_Operation_Button();
                            }
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        }
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_HR = null;
                }
            }
        }
    }
}
