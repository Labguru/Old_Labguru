using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.HR1
{
    public partial class pg_rpt_Track_Pay_Slip : System.Web.UI.Page
    {


        const byte pconstDataSet_Table_ProcessTargetDefination = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.HR_Track_Pay_Slip, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 2);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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

        protected void grdTrackPaySlip_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTrackPaySlip.DataSource = ((DataSet)ViewState["TrackPaySlip"]).Tables[0];
            }
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
              (byte)BL_Common.Common.Enum_SituationID.Ten, 0, 0, objLogin_Information.LoginOrganizationUnitID,
                 objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID); //2 new parameter added by rupesh

            ViewState["ImageButtonClicked"] = false;
            hdfEmplyeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfEmplyeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }


        }

        protected void imgbtnTrackPaySlip_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                        }
                                    }
                                    break;

                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnTrackPaySlip.ID, "", 0, "");

        }

        #endregion

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfEmplyeeID.Value == "")
            {
                ajxmngr.Alert("Please Provide Employee");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                return;
            }
            if (cmbMonth.SelectedValue == "")
            {
                ajxmngr.Alert("Please select Month & year");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbMonth);
                return;
            }


            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet ds = new DataSet();

            ds = objWS_ProductionPlanning.HR_TrackPaySlip_Search_Detail_Information
                (

                Convert.ToInt32(hdfEmplyeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmplyeeID.Value),
                Convert.ToInt32(cmbType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbType.SelectedValue),
                Convert.ToString(cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue),
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID,objLogin_Information.LoginUserID

                );
            grdTrackPaySlip.DataSource = ds;
            grdTrackPaySlip.DataBind();
            ViewState["TrackPaySlip"] = ds;

            if (ds.Tables[0].Rows.Count != 0)
            {
                btnResend.Enabled = ds.Tables[0].Rows.Count <= 3 ? true : false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTrackPaySlip);
            }
            else
            {
                btnResend.Enabled = false;
                ajxmngr.Alert("No Record Found.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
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

                hdfEmplyeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                cmbMonth.SelectedValue = "0";
                cmbType.SelectedValue = "0";
                grdTrackPaySlip.DataSource = null;
                grdTrackPaySlip.DataBind();

                if ((ViewState["TrackPaySlip"] as DataSet) != null)
                {
                    (ViewState["TrackPaySlip"] as DataSet).Tables[0].Rows.Clear();
                    grdTrackPaySlip.DataBind();
                }
                btnResend.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        protected void btnResend_Click(object sender, EventArgs e)
        {
            SendSMS();
        }

        private void SendSMS()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            short varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt;

            string SMSMessageTemplate = new BL_Common.Form_Common_Method().GetSMSMessageText(varSoftwareSubComponentID);
            if (!String.IsNullOrEmpty(SMSMessageTemplate))
            {


                try
                {
                    int varEmployeeID = Convert.ToInt32(hdfEmplyeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmplyeeID.Value);

                    string varmonthYear = cmbMonth.SelectedItem.Text;
                    string Month = varmonthYear.Substring(0, 3);
                    string Year = varmonthYear;
                    Year = Year.Substring(Year.Length - 4);

                    SMSMessageTemplate = SMSMessageTemplate.Replace("<<mmm_year>>", Month + "/" + Year);

                    BL_Common.SMSTransationDTO objSMSTransactionDTO = new BL_Common.SMSTransationDTO();
                    objSMSTransactionDTO.TransactionNumber = Convert.ToString((ViewState["TrackPaySlip"] as DataSet).Tables[0].Rows[0]["Transaction Number"].ToString());
                    objSMSTransactionDTO.CustomerID = varEmployeeID;
                    objSMSTransactionDTO.OrganisationUnitID = 0;
                    objSMSTransactionDTO.SituationDescription = "Employee Pay Slip";
                    objSMSTransactionDTO.ScheduledOn = Convert.ToDateTime(DateTime.Now.ToString());
                    objSMSTransactionDTO.SMSTypeID = 1;
                    objSMSTransactionDTO.MessageText = SMSMessageTemplate;//Get the message from SMS Template Table
                    objSMSTransactionDTO.SentStatus = false;
                    objSMSTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                    objSMSTransactionDTO.SituationCode = varSoftwareSubComponentID;
                    objSMSTransactionDTO.BranchID = 0;
                    objSMSTransactionDTO.JobEntryNo = "";
                    objSMSTransactionDTO.DoctorID = 0;
                    objSMSTransactionDTO.IsManualSMS = true;
                    objSMSTransactionDTO.IsManualEmail = true;
                    objSMSTransactionDTO.FromMonthName = Month;
                    objSMSTransactionDTO.FromYear = Convert.ToInt16(Year);
                    BL_Common.Form_Common_Method.Save_SMSTransaction(objSMSTransactionDTO, null);

                    ajxmngr.Alert("Payslip re-sent successfully");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdTrackPaySlip);
                    btnGetDetails_Click(null, null);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }


            }
            else
            {
                ajxmngr.Alert("SMS template not found");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }


        }
    }
}
